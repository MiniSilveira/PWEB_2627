using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http.Json;
using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

public class AuthApiService(HttpClient http, SessaoUtilizadorService sessao) : IAuthApiService
{
    public async Task<(bool Sucesso, string? Erro)> LoginAsync(LoginRequestDto request)
    {
        try
        {
            var response = await http.PostAsJsonAsync("api/auth/login", request);
            if (!response.IsSuccessStatusCode)
            {
                return (false, "Credenciais inválidas ou erro ao iniciar sessão.");
            }

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (auth is null || string.IsNullOrWhiteSpace(auth.Token))
            {
                return (false, "Resposta inválida do servidor.");
            }

            sessao.DefinirSessao(auth);
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Erro de ligação à API: {ex.Message}");
        }
    }

    public async Task<(bool Sucesso, string? Erro)> RegistarAsync(RegistoRequestDto request)
    {
        try
        {
            var response = await http.PostAsJsonAsync("api/auth/registo", request);
            if (!response.IsSuccessStatusCode)
            {
                var detalhe = await response.Content.ReadAsStringAsync();
                return (false, string.IsNullOrWhiteSpace(detalhe) ? "Não foi possível concluir o registo." : detalhe);
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Erro de ligação à API: {ex.Message}");
        }
    }

    public void Logout()
    {
        sessao.TerminarSessao();
    }
}