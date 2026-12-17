using Microsoft.EntityFrameworkCore;
using MyHotels.API.Data;
using MyHotels.API.DTOs;
using MyHotels.API.Entities;
using MyHotels.API.Erros;
using MyHotels.API.Mappers;

namespace MyHotels.API.Services;

// "A minha reserva" na conta (tabela ReservaItens). As mesmas regras do ReservaLocal da app,
// mas aqui são as que contam: a app pode enganar-se (ou ser enganada), a API não.
public class MinhaReservaService(AppDbContext db) : IMinhaReservaService
{
    private const int MaximoNoites = 30;
    private static DateOnly Hoje => DateOnly.FromDateTime(DateTime.Today);

    // Máximo de unidades: a disponibilidade; 0 se não estiver visível.
    private static int Maximo(Produto p) => p.Visivel ? p.Disponibilidade : 0;

    // null se as datas forem válidas; senão, a mensagem.
    private static string? ValidarDatas(DateOnly checkIn, DateOnly checkOut)
    {
        if (checkIn < Hoje) return "A data de check-in não pode ser no passado.";
        if (checkOut <= checkIn) return "O check-out tem de ser depois do check-in.";
        if (checkOut.DayNumber - checkIn.DayNumber > MaximoNoites) return $"Uma reserva pode ter no máximo {MaximoNoites} noites.";
        return null;
    }

    public async Task<MinhaReservaDto> ObterAsync(string utilizadorId)
    {
        // Sem AsNoTracking: as linhas podem ser corrigidas e gravadas logo a seguir.
        var linhas = await db.ReservaItens
            .Where(r => r.UtilizadorId == utilizadorId)
            .OrderBy(r => r.DataAdicao)
            .Include(r => r.Produto).ThenInclude(p => p.Categoria)
            .Include(r => r.Produto).ThenInclude(p => p.ModoDisponibilizacao)
            .ToListAsync();

        var itens = new List<ItemReservaDto>();
        var avisos = new List<string>();

        foreach (var linha in linhas)
        {
            var alojamento = linha.Produto;

            if (linha.CheckIn < Hoje)
            {
                avisos.Add($"As datas de {alojamento.Nome} já passaram. Foi retirado da reserva.");
                db.ReservaItens.Remove(linha);
                continue;
            }

            var maximo = Maximo(alojamento);
            if (maximo == 0)
            {
                avisos.Add($"{alojamento.Nome} deixou de estar disponível e foi retirado da reserva.");
                db.ReservaItens.Remove(linha);
                continue;
            }

            if (linha.Quantidade > maximo)
            {
                avisos.Add($"Só há {maximo} disponíveis de {alojamento.Nome}. Ajustámos a quantidade.");
                linha.Quantidade = maximo;
            }

            itens.Add(new ItemReservaDto(alojamento.ToDto(), linha.CheckIn, linha.CheckOut, linha.Quantidade));
        }

        await db.SaveChangesAsync();   // sem correções, não faz nada
        return new MinhaReservaDto(itens, avisos);
    }

    public async Task<Resultado<bool>> DefinirAsync(string utilizadorId, int produtoId, DefinirItemReservaDto dto)
    {
        var alojamento = await db.Produtos.FirstOrDefaultAsync(p => p.Id == produtoId);
        if (alojamento is null)
            return Resultado<bool>.NaoEncontrado(CodigosErro.ProdutoNaoEncontrado, $"O alojamento {produtoId} não existe.");

        var erroDatas = ValidarDatas(dto.CheckIn, dto.CheckOut);
        if (erroDatas is not null)
            return Resultado<bool>.Invalido(CodigosErro.DatasInvalidas, erroDatas);

        var maximo = Maximo(alojamento);
        if (maximo == 0)
            return Resultado<bool>.Conflito(CodigosErro.AlojamentoIndisponivel, $"{alojamento.Nome}: de momento não está disponível.");
        if (dto.Quantidade > maximo)
            return Resultado<bool>.Conflito(CodigosErro.DisponibilidadeInsuficiente, $"Só há {maximo} disponíveis de {alojamento.Nome}.");

        // Uma linha por alojamento (índice único): se já existe, muda; se não, cria.
        var linha = await db.ReservaItens.FirstOrDefaultAsync(r => r.UtilizadorId == utilizadorId && r.ProdutoId == produtoId);
        if (linha is null)
        {
            db.ReservaItens.Add(new ReservaItem
            {
                UtilizadorId = utilizadorId,
                ProdutoId = produtoId,
                CheckIn = dto.CheckIn,
                CheckOut = dto.CheckOut,
                Quantidade = dto.Quantidade
            });
        }
        else
        {
            linha.CheckIn = dto.CheckIn;
            linha.CheckOut = dto.CheckOut;
            linha.Quantidade = dto.Quantidade;
        }

        await db.SaveChangesAsync();
        return Resultado<bool>.Ok();
    }

    public async Task RemoverAsync(string utilizadorId, int produtoId) =>
        await db.ReservaItens.Where(r => r.UtilizadorId == utilizadorId && r.ProdutoId == produtoId).ExecuteDeleteAsync();

    // Regra de negócio da reconciliação:
    //  - alojamento só no dispositivo → passa para a conta;
    //  - nos dois, com as MESMAS datas → as unidades somam-se, até à disponibilidade;
    //  - nos dois, com datas DIFERENTES → fica a do dispositivo (a escolha mais recente), com aviso.
    public async Task<MinhaReservaDto> SincronizarAsync(string utilizadorId, List<LinhaReservaDispositivoDto> linhas)
    {
        var avisos = new List<string>();

        var ids = linhas.Select(l => l.ProdutoId).Distinct().ToList();
        var alojamentos = await db.Produtos.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);
        var naConta = await db.ReservaItens.Where(r => r.UtilizadorId == utilizadorId).ToDictionaryAsync(r => r.ProdutoId);

        // Se o mesmo alojamento vier duas vezes, fica a última.
        foreach (var l in linhas.GroupBy(l => l.ProdutoId).Select(g => g.Last()))
        {
            if (!alojamentos.TryGetValue(l.ProdutoId, out var alojamento))
            {
                avisos.Add("Um alojamento da reserva deste dispositivo já não existe.");
                continue;
            }

            if (ValidarDatas(l.CheckIn, l.CheckOut) is not null)
            {
                avisos.Add($"As datas de {alojamento.Nome} neste dispositivo já não são válidas e não passaram para a conta.");
                continue;
            }

            var maximo = Maximo(alojamento);
            if (maximo == 0)
            {
                avisos.Add($"{alojamento.Nome} deixou de estar disponível e não passou para a conta.");
                continue;
            }

            naConta.TryGetValue(l.ProdutoId, out var linha);

            int quantidade;
            if (linha is not null && linha.CheckIn == l.CheckIn && linha.CheckOut == l.CheckOut)
            {
                quantidade = linha.Quantidade + l.Quantidade;   // mesmas datas: soma
            }
            else
            {
                if (linha is not null)
                    avisos.Add($"{alojamento.Nome}: ficaram as datas escolhidas neste dispositivo.");
                quantidade = l.Quantidade;
            }

            if (quantidade > maximo)
            {
                avisos.Add($"Só há {maximo} disponíveis de {alojamento.Nome}: a reserva ficou com {maximo}.");
                quantidade = maximo;
            }

            if (linha is null)
            {
                db.ReservaItens.Add(new ReservaItem
                {
                    UtilizadorId = utilizadorId,
                    ProdutoId = l.ProdutoId,
                    CheckIn = l.CheckIn,
                    CheckOut = l.CheckOut,
                    Quantidade = quantidade
                });
            }
            else
            {
                linha.CheckIn = l.CheckIn;
                linha.CheckOut = l.CheckOut;
                linha.Quantidade = quantidade;
            }
        }

        await db.SaveChangesAsync();
        var reserva = await ObterAsync(utilizadorId);
        return reserva with { Avisos = [.. avisos, .. reserva.Avisos] };
    }
}