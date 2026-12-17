using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// A reserva do visitante, no localStorage. As regras aplicam-se aqui para o cliente perceber logo;
// a validação a sério é na API (aulas B e C).
public class ReservaLocal(IArmazenamentoLocal armazenamento, IAlojamentosApi alojamentosApi) : IReservaEstado
{
    private const string Chave = "myhotels.reserva";
    private const int MaximoNoites = 30;

    private List<LinhaReserva> linhas = [];
    private Task? carregamento;

    // Preços conhecidos (só em memória), para o valor do topo.
    private Dictionary<int, decimal> precos = [];

    public event Action? Mudou;

    public int Total => linhas.Count;

    public decimal? Valor =>
        linhas.All(l => precos.ContainsKey(l.AlojamentoId))
            ? linhas.Sum(l => precos[l.AlojamentoId] * Noites(l) * l.Quantidade)
            : null;

    private static int Noites(LinhaReserva l) => l.CheckOut.DayNumber - l.CheckIn.DayNumber;
    private static DateOnly Hoje => DateOnly.FromDateTime(DateTime.Today);

    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        linhas = await armazenamento.LerAsync<List<LinhaReserva>>(Chave) ?? [];
        Mudou?.Invoke();

        if (linhas.Count > 0)
        {
            var resultado = await alojamentosApi.ObterTodosAsync();
            if (resultado.Sucesso)
            {
                precos = resultado.Dados!.ToDictionary(a => a.Id, a => a.PrecoBase);
                Mudou?.Invoke();
            }
        }
    }

    public LinhaReserva? LinhaDe(int alojamentoId) =>
        linhas.FirstOrDefault(l => l.AlojamentoId == alojamentoId);

    public async Task<ResultadoApi> DefinirAsync(AlojamentoDto alojamento, DateOnly checkIn, DateOnly checkOut, int quantidade)
    {
        await CarregarAsync();

        var maximo = IReservaEstado.Maximo(alojamento);
        if (maximo == 0)
            return ResultadoApi.Falha("ALOJAMENTO_INDISPONIVEL", $"{alojamento.Nome}: de momento não está disponível.");
        if (checkIn < Hoje)
            return ResultadoApi.Falha("DATAS_INVALIDAS", "A data de check-in não pode ser no passado.");
        if (checkOut <= checkIn)
            return ResultadoApi.Falha("DATAS_INVALIDAS", "O check-out tem de ser depois do check-in.");
        if (checkOut.DayNumber - checkIn.DayNumber > MaximoNoites)
            return ResultadoApi.Falha("DATAS_INVALIDAS", $"Uma reserva pode ter no máximo {MaximoNoites} noites.");
        if (quantidade < 1)
            return ResultadoApi.Falha("QUANTIDADE_INVALIDA", "A quantidade tem de ser pelo menos 1.");
        if (quantidade > maximo)
            return ResultadoApi.Falha("DISPONIBILIDADE_INSUFICIENTE", $"Só há {maximo} disponíveis de {alojamento.Nome}.");

        linhas.RemoveAll(l => l.AlojamentoId == alojamento.Id);
        linhas.Add(new LinhaReserva(alojamento.Id, checkIn, checkOut, quantidade));
        precos[alojamento.Id] = alojamento.PrecoBase;
        await GuardarAsync();
        return ResultadoApi.Ok();
    }

    public async Task RemoverAsync(int alojamentoId)
    {
        await CarregarAsync();
        if (linhas.RemoveAll(l => l.AlojamentoId == alojamentoId) > 0)
            await GuardarAsync();
    }

    public async Task LimparAsync()
    {
        await CarregarAsync();
        linhas = [];
        await GuardarAsync();
    }

    public async Task<ResultadoApi<ReservaDetalhe>> ObterDetalheAsync()
    {
        await CarregarAsync();

        if (linhas.Count == 0)
            return ResultadoApi<ReservaDetalhe>.Ok(new ReservaDetalhe([], []));

        var resultado = await alojamentosApi.ObterTodosAsync();
        if (!resultado.Sucesso)
            return ResultadoApi<ReservaDetalhe>.Falha(resultado.Codigo!, resultado.Mensagem!);

        var alojamentos = resultado.Dados!.ToDictionary(a => a.Id);
        precos = resultado.Dados!.ToDictionary(a => a.Id, a => a.PrecoBase);

        var itens = new List<ItemReserva>();
        var avisos = new List<string>();
        var corrigidas = new List<LinhaReserva>();

        foreach (var linha in linhas)
        {
            if (!alojamentos.TryGetValue(linha.AlojamentoId, out var alojamento))
            {
                avisos.Add("Um alojamento da tua reserva já não existe e foi retirado.");
                continue;
            }

            if (linha.CheckIn < Hoje)
            {
                avisos.Add($"As datas de {alojamento.Nome} já passaram. Foi retirado da reserva.");
                continue;
            }

            var maximo = IReservaEstado.Maximo(alojamento);
            if (maximo == 0)
            {
                avisos.Add($"{alojamento.Nome} deixou de estar disponível e foi retirado da reserva.");
                continue;
            }

            var quantidade = linha.Quantidade;
            if (quantidade > maximo)
            {
                avisos.Add($"Só há {maximo} disponíveis de {alojamento.Nome}. Ajustámos a quantidade.");
                quantidade = maximo;
            }

            itens.Add(new ItemReserva(alojamento, linha.CheckIn, linha.CheckOut, quantidade));
            corrigidas.Add(linha with { Quantidade = quantidade });
        }

        if (avisos.Count > 0)
        {
            linhas = corrigidas;
            await GuardarAsync();
        }
        else
        {
            Mudou?.Invoke();   // os preços podem ter mudado: o topo acompanha
        }

        return ResultadoApi<ReservaDetalhe>.Ok(new ReservaDetalhe(itens, avisos));
    }

    private async Task GuardarAsync()
    {
        await armazenamento.GuardarAsync(Chave, linhas);
        Mudou?.Invoke();
    }

    // Aula B (reconciliação): as linhas do dispositivo, para as juntar às da conta.
    public async Task<List<LinhaReserva>> LerLinhasAsync()
    {
        await CarregarAsync();
        return linhas.ToList();
    }
}