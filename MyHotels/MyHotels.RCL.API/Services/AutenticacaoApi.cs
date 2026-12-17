using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Sem ISessaoUtilizador: a sessão usa esta classe para renovar; se esta usasse a sessão,
// cada uma precisava da outra para ser criada (dependência circular).
public class AutenticacaoApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IAutenticacaoApi
{
    public Task<ResultadoApi<SessaoDto>> EntrarAsync(EntrarDto dados) =>
        PostAsync<SessaoDto>("api/auth/entrar", dados);

    public Task<ResultadoApi<SessaoDto>> RenovarAsync(string refreshToken) =>
        PostAsync<SessaoDto>("api/auth/renovar", new { refreshToken });

    public async Task<ResultadoApi> SairAsync(string refreshToken) =>
        await PostAsync<object>("api/auth/sair", new { refreshToken });

    public async Task<ResultadoApi> RegistarAsync(RegistarDto dados) =>
    await PostAsync<object>("api/auth/registar", dados);
}