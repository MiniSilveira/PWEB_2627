using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHotels.RCL.API.Services;

public class ReservaApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), IReservaApi
{
    public Task<ResultadoApi<ReservaDetalhe>> ObterAsync() =>
        GetAsync<ReservaDetalhe>("api/reserva");

    // O corpo é { "checkIn": "2026-12-20", "checkOut": "2026-12-23", "quantidade": 1 }.
    public async Task<ResultadoApi> DefinirAsync(int alojamentoId, DateOnly checkIn, DateOnly checkOut, int quantidade) =>
        await PutAsync<object>($"api/reserva/{alojamentoId}", new { checkIn, checkOut, quantidade });

    public async Task<ResultadoApi> RemoverAsync(int alojamentoId) =>
        await DeleteAsync<object>($"api/reserva/{alojamentoId}");

    // A API chama ao alojamento "produtoId": converte-se cada linha antes de enviar.
    public Task<ResultadoApi<ReservaDetalhe>> SincronizarAsync(List<LinhaReserva> linhas) =>
        PostAsync<ReservaDetalhe>("api/reserva/sincronizar",
            linhas.Select(l => new { produtoId = l.AlojamentoId, l.CheckIn, l.CheckOut, l.Quantidade }).ToList());
}