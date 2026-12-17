using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Como o ContaApi: cada pedido leva o token (e, se tiver expirado, é renovado).
public class FavoritosApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), IFavoritosApi
{
    public Task<ResultadoApi<List<AlojamentoDto>>> ObterAsync() =>
        GetAsync<List<AlojamentoDto>>("api/favoritos");

    // PUT sem corpo: o alojamento vai no endereço.
    public async Task<ResultadoApi> AdicionarAsync(int alojamentoId) =>
        await PutAsync<object>($"api/favoritos/{alojamentoId}", null);

    public async Task<ResultadoApi> RemoverAsync(int alojamentoId) =>
        await DeleteAsync<object>($"api/favoritos/{alojamentoId}");

    public Task<ResultadoApi<List<AlojamentoDto>>> SincronizarAsync(List<int> alojamentoIds) =>
        PostAsync<List<AlojamentoDto>>("api/favoritos/sincronizar", alojamentoIds);
}