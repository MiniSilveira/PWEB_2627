using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHotels.RCL.API.Services;

// "A minha reserva" guardada na conta: /api/reserva. Precisa de sessão.
// O JSON da API ({ "itens": [...], "avisos": [...] }) lê-se diretamente para o ReservaDetalhe.
public interface IReservaApi
{
    Task<ResultadoApi<ReservaDetalhe>> ObterAsync();
    Task<ResultadoApi> DefinirAsync(int alojamentoId, DateOnly checkIn, DateOnly checkOut, int quantidade);
    Task<ResultadoApi> RemoverAsync(int alojamentoId);

    // Junta a reserva do dispositivo à da conta (mesmas datas: soma; datas diferentes: fica a do dispositivo).
    Task<ResultadoApi<ReservaDetalhe>> SincronizarAsync(List<LinhaReserva> linhas);
}