using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Os favoritos guardados na conta: /api/favoritos. Precisa de sessão (o token diz de quem são).
public interface IFavoritosApi
{
    Task<ResultadoApi<List<AlojamentoDto>>> ObterAsync();
    Task<ResultadoApi> AdicionarAsync(int alojamentoId);
    Task<ResultadoApi> RemoverAsync(int alojamentoId);

    // Junta os favoritos do dispositivo aos da conta e devolve a lista completa.
    Task<ResultadoApi<List<AlojamentoDto>>> SincronizarAsync(List<int> alojamentoIds);
}