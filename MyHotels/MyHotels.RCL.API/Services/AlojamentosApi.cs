using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

public class AlojamentosApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IAlojamentosApi
{
    public Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync(int? categoriaId = null, string? pesquisa = null)
    {
        var filtros = new List<string>();
        if (categoriaId is > 0)
            filtros.Add($"categoriaId={categoriaId}");
        if (!string.IsNullOrWhiteSpace(pesquisa))
            filtros.Add($"pesquisa={Uri.EscapeDataString(pesquisa.Trim())}");

        var endereco = filtros.Count == 0 ? "api/produtos" : "api/produtos?" + string.Join("&", filtros);
        return GetAsync<List<AlojamentoDto>>(endereco);
    }

    public Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id) =>
        GetAsync<AlojamentoDto>($"api/produtos/{id}");
}