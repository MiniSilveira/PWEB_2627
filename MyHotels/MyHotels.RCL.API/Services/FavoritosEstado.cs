using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Os favoritos com dois destinos: sem sessão → dispositivo (FavoritosLocais); com sessão → conta (/api/favoritos).
// Ao carregar com sessão, os do dispositivo vão para /sincronizar e o dispositivo é limpo.
public class FavoritosEstado : IFavoritosEstado, IDisposable
{
    private readonly FavoritosLocais local;
    private readonly IFavoritosApi api;
    private readonly ISessaoUtilizador sessao;

    private bool naConta;
    private HashSet<int> ids = [];
    private Task? carregamento;

    public event Action? Mudou;

    public FavoritosEstado(FavoritosLocais local, IFavoritosApi api, ISessaoUtilizador sessao)
    {
        this.local = local;
        this.api = api;
        this.sessao = sessao;
        local.Mudou += AvisarSeLocal;
        sessao.Mudou += Recarregar;   // entrou ou saiu (MAUI): lê outra vez, do destino certo
    }

    public int Total => naConta ? ids.Count : local.Total;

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

        var doDispositivo = await local.LerIdsAsync();
        var resultado = doDispositivo.Count > 0
            ? await api.SincronizarAsync(doDispositivo)
            : await api.ObterAsync();

        if (resultado.Sucesso)
        {
            ids = resultado.Dados!.Select(a => a.Id).ToHashSet();
            // Só se limpa depois de a API guardar: se falhar, nada se perde.
            if (doDispositivo.Count > 0)
                await local.LimparAsync();
        }
        Mudou?.Invoke();
    }

    public bool EFavorito(int alojamentoId) => naConta ? ids.Contains(alojamentoId) : local.EFavorito(alojamentoId);

    public async Task<ResultadoApi<bool>> AlternarAsync(int alojamentoId)
    {
        await CarregarAsync();
        if (!naConta)
            return await local.AlternarAsync(alojamentoId);

        var ficaFavorito = !ids.Contains(alojamentoId);
        var resultado = ficaFavorito ? await api.AdicionarAsync(alojamentoId) : await api.RemoverAsync(alojamentoId);
        if (!resultado.Sucesso)
            return ResultadoApi<bool>.Falha(resultado.Codigo!, resultado.Mensagem!);

        if (ficaFavorito) ids.Add(alojamentoId);
        else ids.Remove(alojamentoId);

        Mudou?.Invoke();
        return ResultadoApi<bool>.Ok(ficaFavorito);
    }

    public async Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync()
    {
        await CarregarAsync();
        if (!naConta)
            return await local.ObterAlojamentosAsync();

        // Na conta, a API já devolve os alojamentos com os dados atuais.
        var resultado = await api.ObterAsync();
        if (resultado.Sucesso)
            ids = resultado.Dados!.Select(a => a.Id).ToHashSet();
        return resultado;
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