using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Favoritos do visitante: só os ids, no localStorage.
public class FavoritosLocais(IArmazenamentoLocal armazenamento, IAlojamentosApi alojamentosApi) : IFavoritosEstado
{
    private const string Chave = "myhotels.favoritos";

    private HashSet<int> ids = [];
    private Task? carregamento;

    public event Action? Mudou;
    public int Total => ids.Count;

    // Lê uma só vez; as chamadas seguintes esperam pela mesma leitura.
    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        ids = await armazenamento.LerAsync<HashSet<int>>(Chave) ?? [];
        Mudou?.Invoke();
    }

    public bool EFavorito(int alojamentoId) => ids.Contains(alojamentoId);

    public async Task<ResultadoApi<bool>> AlternarAsync(int alojamentoId)
    {
        await CarregarAsync();

        var ficouFavorito = !ids.Remove(alojamentoId);
        if (ficouFavorito)
            ids.Add(alojamentoId);

        await armazenamento.GuardarAsync(Chave, ids);
        Mudou?.Invoke();
        return ResultadoApi<bool>.Ok(ficouFavorito);
    }

    // Aula B (reconciliação): os ids do dispositivo, para os juntar aos da conta...
    public async Task<List<int>> LerIdsAsync()
    {
        await CarregarAsync();
        return ids.ToList();
    }

    // ...e, depois de juntos, o dispositivo fica limpo: a conta passa a ser a única verdade.
    public async Task LimparAsync()
    {
        ids = [];
        await armazenamento.GuardarAsync(Chave, ids);
        Mudou?.Invoke();
    }

    public async Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync()
    {
        await CarregarAsync();
        if (ids.Count == 0)
            return ResultadoApi<List<AlojamentoDto>>.Ok([]);

        var resultado = await alojamentosApi.ObterTodosAsync();
        if (!resultado.Sucesso)
            return resultado;

        return ResultadoApi<List<AlojamentoDto>>.Ok(resultado.Dados!.Where(a => ids.Contains(a.Id)).ToList());
    }
}