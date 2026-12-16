using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;
using Microsoft.JSInterop;

namespace MyHotels.RCL.API.Services;

// Chama localStorage.getItem/setItem/removeItem do browser (JS interop). Os valores vão em JSON.
// Na Web exige a página já ligada ao browser: é por isso que o prerender está desligado.
public class ArmazenamentoLocal(IJSRuntime js) : IArmazenamentoLocal
{
    public async Task<T?> LerAsync<T>(string chave)
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", chave);
            return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json);
        }
        catch (Exception)
        {
            return default;   // texto estragado: começa do zero
        }
    }

    public async Task GuardarAsync<T>(string chave, T valor) =>
        await js.InvokeVoidAsync("localStorage.setItem", chave, JsonSerializer.Serialize(valor));

    public async Task ApagarAsync(string chave) =>
        await js.InvokeVoidAsync("localStorage.removeItem", chave);
}