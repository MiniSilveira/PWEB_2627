using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

public class ReservasApiService(HttpClient http, SessaoUtilizadorService sessao) : IReservasApiService
{
    private void AplicarToken()
    {
        http.DefaultRequestHeaders.Authorization = !string.IsNullOrWhiteSpace(sessao.Token)
            ? new AuthenticationHeaderValue("Bearer", sessao.Token)
            : null;
    }

    public async Task<List<ReservaDto>> ObterMinhasReservasAsync()
    {
        try
        {
            AplicarToken();
            return await http.GetFromJsonAsync<List<ReservaDto>>("api/reservas/minhas") ?? [];
        }
        catch
        {
            return [];
        }
    }

    public async Task<(bool Sucesso, string? Erro)> SubmeterReservaAsync(CriarReservaRequestDto request)
    {
        try
        {
            AplicarToken();
            var response = await http.PostAsJsonAsync("api/reservas", request);
            if (!response.IsSuccessStatusCode)
            {
                var detalhe = await response.Content.ReadAsStringAsync();
                return (false, string.IsNullOrWhiteSpace(detalhe) ? "Erro ao submeter a reserva." : detalhe);
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Erro de ligação à API: {ex.Message}");
        }
    }
}