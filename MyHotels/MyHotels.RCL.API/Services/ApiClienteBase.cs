using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MyHotels.RCL.API.Services;

// Base de todos os serviços: faz o pedido e transforma QUALQUER resposta num ResultadoApi.
//   2xx → Ok | 4xx/5xx → Falha com o "codigo"/"detail" da API
//   sem ligação → SEM_LIGACAO | 15 s sem resposta → SEM_RESPOSTA
public abstract class ApiClienteBase(IHttpClientFactory fabrica)
{
    protected Task<ResultadoApi<T>> GetAsync<T>(string endereco) =>
        EnviarAsync<T>(new HttpRequestMessage(HttpMethod.Get, endereco));

    // Na aula B é aqui que entra o token, uma vez para todos os serviços.
    protected async Task<ResultadoApi<T>> EnviarAsync<T>(HttpRequestMessage pedido)
    {
        var http = fabrica.CreateClient(ApiConfig.NomeCliente);

        try
        {
            using var resposta = await http.SendAsync(pedido);

            if (!resposta.IsSuccessStatusCode)
                return await FalhaDaRespostaAsync<T>(resposta);

            if (resposta.StatusCode == HttpStatusCode.NoContent)
                return ResultadoApi<T>.Ok(default!);

            var dados = await resposta.Content.ReadFromJsonAsync<T>();
            return ResultadoApi<T>.Ok(dados!);
        }
        catch (HttpRequestException) { return Falha<T>(MensagensErro.SemLigacao); }
        catch (TaskCanceledException) { return Falha<T>(MensagensErro.SemResposta); }
        catch (JsonException) { return Falha<T>(MensagensErro.RespostaInvalida); }
        catch (Exception ex)
        {
            // Qualquer outra coisa (ex.: a resposta não era JSON): nunca chega à página.
            Console.WriteLine($"[ApiClienteBase] {pedido.Method} {pedido.RequestUri}: {ex}");
            return Falha<T>(MensagensErro.RespostaInvalida);
        }
    }

    private static async Task<ResultadoApi<T>> FalhaDaRespostaAsync<T>(HttpResponseMessage resposta)
    {
        ErroDaApi? erro = null;
        try { erro = await resposta.Content.ReadFromJsonAsync<ErroDaApi>(); }
        catch (Exception) { /* o corpo não era um ProblemDetails */ }

        var codigo = erro?.Codigo ?? CodigoDoStatus(resposta.StatusCode);
        return ResultadoApi<T>.Falha(codigo, MensagensErro.Traduzir(codigo, erro?.Detail));
    }

    private static ResultadoApi<T> Falha<T>(string codigo) =>
        ResultadoApi<T>.Falha(codigo, MensagensErro.Traduzir(codigo));

    private static string CodigoDoStatus(HttpStatusCode status) => status switch
    {
        HttpStatusCode.Unauthorized => "NAO_AUTENTICADO",
        HttpStatusCode.Forbidden => "SEM_PERMISSAO",
        HttpStatusCode.NotFound => "NAO_ENCONTRADO",
        >= HttpStatusCode.InternalServerError => "ERRO_INTERNO",
        _ => MensagensErro.RespostaInvalida
    };

    // Os campos do ProblemDetails da API que interessam.
    private class ErroDaApi
    {
        public string? Codigo { get; set; }
        public string? Detail { get; set; }
    }
}