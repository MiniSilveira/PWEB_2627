using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Com ISessaoUtilizador: o ApiClienteBase junta o token e renova-o sozinho se tiver expirado.
// Esta classe não tem uma linha sobre tokens.
public class ContaApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), IContaApi
{
    public Task<ResultadoApi<ContaDto>> ObterAsync() =>
        GetAsync<ContaDto>("api/auth/me");

    public async Task<ResultadoApi> AtualizarAsync(AtualizarContaDto dados) =>
        await PutAsync<object>("api/auth/me", dados);
}