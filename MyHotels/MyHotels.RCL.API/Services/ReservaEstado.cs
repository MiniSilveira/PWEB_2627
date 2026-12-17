using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// "A minha reserva" com dois destinos: sem sessão → dispositivo (ReservaLocal); com sessão → conta (/api/reserva).
// Na conta, as regras (datas, disponibilidade) são verificadas pela API: a mensagem que se vê é a dela.
public class ReservaEstado : IReservaEstado, IDisposable
{
    private readonly ReservaLocal local;
    private readonly IReservaApi api;
    private readonly ISessaoUtilizador sessao;

    private bool naConta;
    private List<ItemReserva> itens = [];   // chegam prontas da API, com o alojamento (e o preço)
    private Task? carregamento;
    private readonly List<string> avisos = [];

    public event Action? Mudou;

    public ReservaEstado(ReservaLocal local, IReservaApi api, ISessaoUtilizador sessao)
    {
        this.local = local;
        this.api = api;
        this.sessao = sessao;
        local.Mudou += AvisarSeLocal;
        sessao.Mudou += Recarregar;
    }

    public int Total => naConta ? itens.Count : local.Total;
    public decimal? Valor => naConta ? itens.Sum(i => i.Subtotal) : local.Valor;

    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        naConta = await sessao.ObterTokenAsync() is not null;
        if (!naConta)
        {
            await local.CarregarAsync();
            Mudou?.Invoke();
            return;
        }

        var doDispositivo = await local.LerLinhasAsync();
        var resultado = doDispositivo.Count > 0
            ? await api.SincronizarAsync(doDispositivo)
            : await api.ObterAsync();

        if (resultado.Sucesso)
        {
            itens = resultado.Dados!.Itens;
            if (doDispositivo.Count > 0)
            {
                await local.LimparAsync();
                avisos.Add("A reserva deste dispositivo juntou-se à da tua conta.");
            }
            avisos.AddRange(resultado.Dados!.Avisos);
        }
        else
        {
            avisos.Add(resultado.Mensagem!);
        }
        Mudou?.Invoke();
    }

    public LinhaReserva? LinhaDe(int alojamentoId)
    {
        if (!naConta)
            return local.LinhaDe(alojamentoId);

        var item = itens.FirstOrDefault(i => i.Alojamento.Id == alojamentoId);
        return item is null ? null : new LinhaReserva(alojamentoId, item.CheckIn, item.CheckOut, item.Quantidade);
    }

    public async Task<ResultadoApi> DefinirAsync(AlojamentoDto alojamento, DateOnly checkIn, DateOnly checkOut, int quantidade)
    {
        await CarregarAsync();
        if (!naConta)
            return await local.DefinirAsync(alojamento, checkIn, checkOut, quantidade);

        var resultado = await api.DefinirAsync(alojamento.Id, checkIn, checkOut, quantidade);
        if (!resultado.Sucesso)
            return resultado;   // "Só há 2 disponíveis de …", "O check-out tem de ser depois do check-in."

        // A API aceitou: atualiza a cópia em memória (sem pedir a reserva toda outra vez).
        var novo = new ItemReserva(alojamento, checkIn, checkOut, quantidade);
        var posicao = itens.FindIndex(i => i.Alojamento.Id == alojamento.Id);
        if (posicao >= 0) itens[posicao] = novo;
        else itens.Add(novo);

        Mudou?.Invoke();
        return resultado;
    }

    public async Task RemoverAsync(int alojamentoId)
    {
        await CarregarAsync();
        if (!naConta)
        {
            await local.RemoverAsync(alojamentoId);
            return;
        }

        var resultado = await api.RemoverAsync(alojamentoId);
        if (resultado.Sucesso && itens.RemoveAll(i => i.Alojamento.Id == alojamentoId) > 0)
            Mudou?.Invoke();
    }

    // A API não tem "apagar tudo": remove-se linha a linha.
    public async Task LimparAsync()
    {
        await CarregarAsync();
        if (!naConta)
        {
            await local.LimparAsync();
            return;
        }

        foreach (var item in itens.ToList())
            if ((await api.RemoverAsync(item.Alojamento.Id)).Sucesso)
                itens.Remove(item);

        Mudou?.Invoke();
    }

    public async Task<ResultadoApi<ReservaDetalhe>> ObterDetalheAsync()
    {
        await CarregarAsync();
        if (!naConta)
            return await local.ObterDetalheAsync();

        // A API já corrige a reserva (datas passadas, disponibilidade) e manda os avisos.
        var resultado = await api.ObterAsync();
        if (resultado.Sucesso)
        {
            itens = resultado.Dados!.Itens;
            Mudou?.Invoke();
        }
        return resultado;
    }

    public List<string> RetirarAvisos()
    {
        var copia = avisos.ToList();
        avisos.Clear();
        return copia;
    }

    private void AvisarSeLocal()
    {
        if (!naConta) Mudou?.Invoke();
    }

    private void Recarregar()
    {
        carregamento = null;
        _ = CarregarAsync();
    }

    public void Dispose()
    {
        local.Mudou -= AvisarSeLocal;
        sessao.Mudou -= Recarregar;
    }
}