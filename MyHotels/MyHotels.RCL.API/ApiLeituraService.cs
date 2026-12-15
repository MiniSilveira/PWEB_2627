using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http.Json;
using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API;

public class ApiLeituraService
{
    private readonly HttpClient _httpClient;

    public ApiLeituraService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CategoriaItemDto>> ObterCategoriasAsync()
    {
        var resposta = await _httpClient.GetFromJsonAsync<List<CategoriaItemDto>>("api/categorias");
        return resposta ?? new List<CategoriaItemDto>();
    }

    public async Task<List<AlojamentoItemDto>> ObterAlojamentosAsync(int? categoriaId = null, string? pesquisa = null)
    {
        var query = new List<string>();
        if (categoriaId.HasValue)
            query.Add($"categoriaId={categoriaId.Value}");
        if (!string.IsNullOrWhiteSpace(pesquisa))
            query.Add($"pesquisa={Uri.EscapeDataString(pesquisa.Trim())}");

        var url = query.Count > 0
            ? $"api/produtos?{string.Join("&", query)}"
            : "api/produtos";

        var resposta = await _httpClient.GetFromJsonAsync<List<AlojamentoItemDto>>(url);
        return resposta ?? new List<AlojamentoItemDto>();
    }
}