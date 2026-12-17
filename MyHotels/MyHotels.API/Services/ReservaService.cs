using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using MyHotels.API.Autenticacao;
using MyHotels.API.Data;
using MyHotels.API.DTOs;
using MyHotels.API.Entities;
using MyHotels.API.Erros;
using MyHotels.API.Mappers;

namespace MyHotels.API.Services;

// As reservas efetivas dos clientes (aula C). Duas ideias em quase todos os métodos:
//
// 1. TRANSAÇÃO: criar a reserva, descontar a disponibilidade e esvaziar "A minha reserva"
//    acontece tudo, ou nada. Sair antes do CommitAsync (return ou exceção) = rollback automático.
//
// 2. "SÓ MUDA SE AINDA ESTIVER COMO EU LI": UPDATE com condição (ExecuteUpdateAsync).
//    A disponibilidade só desce se ainda houver; o estado só muda se ainda for o que se leu.
//    Dois clientes ao mesmo tempo nunca ficam com o último quarto.
public class ReservaService(AppDbContext db) : IReservaService
{
    private static DateOnly Hoje => DateOnly.FromDateTime(DateTime.Today);

    // ---------- Criar ----------

    public async Task<Resultado<ReservaDto>> CriarAsync(string utilizadorId, string nome, CriarReservaDto dados)
    {
        var conta = await db.Users.Include(u => u.morada).FirstOrDefaultAsync(u => u.Id == utilizadorId);
        if (conta is null)
            return Resultado<ReservaDto>.NaoEncontrado(CodigosErro.ContaNaoEncontrada, "A conta já não existe.");

        // "A minha reserva" guardada na API (aula B): daqui vêm os alojamentos, as datas e as unidades.
        var itens = await db.ReservaItens
            .Where(r => r.UtilizadorId == utilizadorId)
            .Include(r => r.Produto).ThenInclude(p => p.ModoDisponibilizacao)
            .OrderBy(r => r.DataAdicao)
            .ToListAsync();

        if (itens.Count == 0)
            return Resultado<ReservaDto>.Invalido(CodigosErro.ReservaVazia, "A tua reserva está vazia.");

        // A morada de faturação é uma CÓPIA (linha nova): se o cliente mudar a da conta, a reserva não muda.
        var faturacao = dados.MoradaFaturacao is not null
            ? ReservaMapper.NovaMorada(dados.MoradaFaturacao)
            : conta.morada is null ? null : ReservaMapper.NovaMorada(conta.morada);
        if (faturacao is null)
            return Resultado<ReservaDto>.Invalido(CodigosErro.MoradaEmFalta,
                "Indica a morada de faturação: a tua conta ainda não tem morada.");

        var reserva = new Reserva
        {
            // Número provisório e único: o definitivo (MH-2026-000123) precisa do Id.
            Numero = "TMP-" + Guid.NewGuid().ToString("N")[..16],
            UtilizadorId = utilizadorId,
            Estado = EstadoReserva.AguardaPagamento,
            NomeCliente = conta.Nome ?? conta.Email ?? "",
            EmailCliente = conta.Email ?? "",
            TelemovelCliente = dados.Telemovel ?? conta.PhoneNumber,
            NifFaturacao = dados.Nif,
            MoradaFaturacao = faturacao
        };

        // A partir daqui, tudo ou nada.
        await using var transacao = await db.Database.BeginTransactionAsync();

        foreach (var item in itens)
        {
            var alojamento = item.Produto;

            // Datas que já passaram não tiram unidades: a linha fica com 0 confirmadas.
            var confirmada = item.CheckIn < Hoje ? 0 : await ReservarAsync(alojamento.Id, item.Quantidade);
            var noites = item.CheckOut.DayNumber - item.CheckIn.DayNumber;

            // A linha copia o alojamento como está agora (nome, regime, preço, IVA).
            reserva.Linhas.Add(new LinhaReserva
            {
                ProdutoId = alojamento.Id,
                NomeAlojamento = alojamento.Nome ?? "",
                DetalheAlojamento = alojamento.Detalhe,
                RegimeNome = alojamento.ModoDisponibilizacao?.Nome,
                CheckIn = item.CheckIn,
                CheckOut = item.CheckOut,
                Noites = noites,
                PrecoNoite = alojamento.PrecoBase,
                TaxaIva = alojamento.TaxaIva,
                QuantidadePedida = item.Quantidade,
                QuantidadeConfirmada = confirmada,
                TotalLinha = alojamento.PrecoBase * noites * confirmada
            });
        }

        // Nada disponível: não há reserva. Sai sem Commit: a transação desfaz tudo.
        if (reserva.Linhas.All(l => l.QuantidadeConfirmada == 0))
            return Resultado<ReservaDto>.Conflito(CodigosErro.DisponibilidadeInsuficiente,
                "Nenhum alojamento da tua reserva está disponível. Não foi criada nenhuma reserva.");

        // Totais. Os preços já incluem IVA: sem IVA por linha = total / (1 + taxa), a cêntimos; IVA = diferença.
        reserva.Total = reserva.Linhas.Sum(l => l.TotalLinha);
        reserva.TotalSemIva = reserva.Linhas.Sum(l =>
            Math.Round(l.TotalLinha / (1 + l.TaxaIva / 100m), 2, MidpointRounding.AwayFromZero));
        reserva.TotalIva = reserva.Total - reserva.TotalSemIva;

        var faltas = reserva.Linhas.Count(l => l.QuantidadeConfirmada < l.QuantidadePedida);
        reserva.Acoes.Add(NovaAcao(null, EstadoReserva.AguardaPagamento, utilizadorId, nome,
            faltas == 0
                ? "Reserva criada."
                : $"Reserva criada. Sem disponibilidade suficiente para {faltas} alojamento(s)."));

        db.Reservas.Add(reserva);
        db.ReservaItens.RemoveRange(itens);   // "A minha reserva" esvazia
        await db.SaveChangesAsync();

        // Já há Id: o número definitivo.
        reserva.Numero = $"MH-{reserva.Data:yyyy}-{reserva.Id:D6}";
        await db.SaveChangesAsync();

        await transacao.CommitAsync();
        return Resultado<ReservaDto>.Ok(reserva.ToDto());
    }

    // Tira da disponibilidade até "pedida" unidades. Devolve quantas conseguiu (0 se não havia).
    private async Task<int> ReservarAsync(int produtoId, int pedida)
    {
        // Até 3 tentativas: entre ler e descontar, outro cliente pode ter levado alguma.
        for (var tentativa = 1; tentativa <= 3; tentativa++)
        {
            // 1. Quantas há agora? Um alojamento invisível conta como 0.
            var disponivel = await db.Produtos
                .Where(p => p.Id == produtoId && p.Visivel)
                .Select(p => p.Disponibilidade)
                .FirstOrDefaultAsync();

            var quantidade = Math.Min(pedida, disponivel);
            if (quantidade <= 0)
                return 0;

            // 2. Desconta, mas só se ainda houver. Um único UPDATE:
            //    UPDATE Produtos SET Disponibilidade = Disponibilidade - 2
            //    WHERE Id = 7 AND Visivel = 1 AND Disponibilidade >= 2
            var alteradas = await db.Produtos
                .Where(p => p.Id == produtoId && p.Visivel && p.Disponibilidade >= quantidade)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Disponibilidade, p => p.Disponibilidade - quantidade));

            // 1 linha: conseguiu. 0: alguém levou entretanto; volta a ler.
            if (alteradas == 1)
                return quantidade;
        }
        return 0;
    }

    // ---------- Listar e obter ----------

    public async Task<PaginaDto<ReservaResumoDto>> ListarAsync(string utilizadorId, FiltroReservasDto filtro)
    {
        // Só as do cliente. A consulta vai crescendo; só vai à BD no CountAsync e no ToListAsync.
        var consulta = db.Reservas.AsNoTracking().Where(r => r.UtilizadorId == utilizadorId);

        if (!string.IsNullOrWhiteSpace(filtro.Estado))
            consulta = consulta.Where(r => r.Estado == filtro.Estado);
        if (filtro.De is DateTime de)
            consulta = consulta.Where(r => r.Data >= de.Date);
        if (filtro.Ate is DateTime ate)
            consulta = consulta.Where(r => r.Data < ate.Date.AddDays(1));

        consulta = filtro.Ordem switch
        {
            "antigas" => consulta.OrderBy(r => r.Data),
            "maior" => consulta.OrderByDescending(r => r.Total).ThenByDescending(r => r.Data),
            "menor" => consulta.OrderBy(r => r.Total).ThenByDescending(r => r.Data),
            _ => consulta.OrderByDescending(r => r.Data)
        };

        var total = await consulta.CountAsync();
        var itens = await consulta
            .Skip((filtro.Pagina - 1) * filtro.PorPagina)
            .Take(filtro.PorPagina)
            .Select(r => new ReservaResumoDto(
                r.Id, r.Numero, r.Data, r.Estado, EstadoReserva.Nome(r.Estado),
                r.Linhas.Count(l => l.QuantidadeConfirmada > 0),
                r.Linhas.Min(l => (DateOnly?)l.CheckIn),
                r.Linhas.Any(l => l.QuantidadeConfirmada < l.QuantidadePedida),
                r.Total))
            .ToListAsync();

        return new PaginaDto<ReservaResumoDto>(itens, total, filtro.Pagina, filtro.PorPagina);
    }

    public async Task<Resultado<ReservaDto>> ObterAsync(string utilizadorId, int id)
    {
        var reserva = await Completa()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.UtilizadorId == utilizadorId);

        return reserva is null ? NaoEncontrada() : Resultado<ReservaDto>.Ok(reserva.ToDto());
    }

    // ---------- Pagar e cancelar ----------

    public async Task<Resultado<ReservaDto>> PagarAsync(string utilizadorId, string nome, int id)
    {
        var estado = await EstadoAtualAsync(utilizadorId, id);
        if (estado is null)
            return NaoEncontrada();
        if (estado != EstadoReserva.AguardaPagamento)
            return Resultado<ReservaDto>.Conflito(CodigosErro.ReservaEstadoInvalido,
                "Esta reserva já não está à espera de pagamento.");

        // O "banco" demora a responder (a app mostra o loader). Fica FORA da transação: transações curtas.
        await Task.Delay(TimeSpan.FromSeconds(2));
        var referencia = $"SIM-{RandomNumberGenerator.GetInt32(10_000_000, 100_000_000)}";

        await using var transacao = await db.Database.BeginTransactionAsync();

        // Só passa a Paga se ainda estiver por pagar (o cliente pode ter cancelado noutro separador).
        DateTime? agora = DateTime.UtcNow;
        var alteradas = await db.Reservas
            .Where(r => r.Id == id && r.Estado == EstadoReserva.AguardaPagamento)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Estado, EstadoReserva.Paga)
                .SetProperty(r => r.DataPagamento, agora)
                .SetProperty(r => r.ReferenciaPagamento, referencia));
        if (alteradas == 0)
            return Resultado<ReservaDto>.Conflito(CodigosErro.ReservaEstadoInvalido,
                "A reserva mudou entretanto. Atualiza a página.");

        db.AcoesReserva.Add(Acao(id, EstadoReserva.AguardaPagamento, EstadoReserva.Paga,
            utilizadorId, nome, $"Pagamento simulado ({referencia})."));
        await db.SaveChangesAsync();

        await transacao.CommitAsync();
        return await ObterAsync(utilizadorId, id);
    }

    public async Task<Resultado<ReservaDto>> CancelarAsync(string utilizadorId, string nome, int id, string? motivo)
    {
        var estado = await EstadoAtualAsync(utilizadorId, id);
        if (estado is null)
            return NaoEncontrada();
        if (!EstadoReserva.ClientePodeCancelar(estado))
            return Resultado<ReservaDto>.Conflito(CodigosErro.ReservaEstadoInvalido,
                $"A reserva está \"{EstadoReserva.Nome(estado)}\": já não pode ser cancelada.");

        await using var transacao = await db.Database.BeginTransactionAsync();

        // 1. O estado só muda se ainda for o que se leu (a loja pode ter confirmado entretanto).
        var alteradas = await db.Reservas
            .Where(r => r.Id == id && r.Estado == estado)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Estado, EstadoReserva.Cancelada));
        if (alteradas == 0)
            return Resultado<ReservaDto>.Conflito(CodigosErro.ReservaEstadoInvalido,
                "A reserva mudou entretanto. Atualiza a página.");

        // 2. As unidades voltam (na mesma transação). 3. O histórico.
        await ReporDisponibilidadeAsync(db, id);

        var descricao = "Cancelada pelo cliente."
            + (string.IsNullOrWhiteSpace(motivo) ? "" : $" Motivo: {motivo.Trim()}")
            + (EstadoReserva.JaPaga(estado) ? " Reembolso simulado." : "")
            + " Disponibilidade reposta.";
        db.AcoesReserva.Add(Acao(id, estado, EstadoReserva.Cancelada, utilizadorId, nome, descricao));
        await db.SaveChangesAsync();

        await transacao.CommitAsync();
        return await ObterAsync(utilizadorId, id);
    }

    // Devolve à disponibilidade o que cada linha tinha confirmado.
    // public static: a Gestão faz o mesmo (lá, numa cópia deste método).
    public static async Task ReporDisponibilidadeAsync(AppDbContext contexto, int reservaId)
    {
        var linhas = await contexto.LinhasReserva
            .Where(l => l.ReservaId == reservaId && l.QuantidadeConfirmada > 0)
            .Select(l => new { l.ProdutoId, l.QuantidadeConfirmada })
            .ToListAsync();

        foreach (var linha in linhas)
        {
            await contexto.Produtos
                .Where(p => p.Id == linha.ProdutoId)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Disponibilidade, p => p.Disponibilidade + linha.QuantidadeConfirmada));
        }
    }

    // ---------- Ajudantes ----------

    // A reserva com tudo o que o detalhe mostra.
    private IQueryable<Reserva> Completa() => db.Reservas
        .Include(r => r.MoradaFaturacao)
        .Include(r => r.Linhas)
        .Include(r => r.Acoes);

    // O estado de uma reserva do cliente (null: não existe ou é de outro cliente).
    private Task<string?> EstadoAtualAsync(string utilizadorId, int id) => db.Reservas
        .Where(r => r.Id == id && r.UtilizadorId == utilizadorId)
        .Select(r => r.Estado)
        .FirstOrDefaultAsync();

    // Na API, quem age é sempre um cliente.
    private static AcaoReserva NovaAcao(string? anterior, string novo, string utilizadorId, string nome, string descricao) => new()
    {
        EstadoAnterior = anterior,
        EstadoNovo = novo,
        Descricao = descricao,
        UtilizadorId = utilizadorId,
        NomeUtilizador = nome,
        Perfil = Perfis.Cliente
    };

    private static AcaoReserva Acao(int reservaId, string anterior, string novo, string utilizadorId, string nome, string descricao)
    {
        var acao = NovaAcao(anterior, novo, utilizadorId, nome, descricao);
        acao.ReservaId = reservaId;
        return acao;
    }

    private static Resultado<ReservaDto> NaoEncontrada() =>
        Resultado<ReservaDto>.NaoEncontrado(CodigosErro.ReservaNaoEncontrada, "Não encontrámos esta reserva.");
}