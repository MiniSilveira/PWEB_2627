using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MyHotels.RCL.API.Services;

// Base de todos os serviços: transforma QUALQUER resposta num ResultadoApi.
// Aula B: os serviços que precisam de sessão (favoritos e reserva na conta, perfil) passam a ISessaoUtilizador.
// Com ela: 1) junta o token; 2) num 401, renova e repete UMA vez; 3) se não der, "A sessão terminou".
// O "= null" deixa os serviços do catálogo (públicos) como estavam.
public abstract class ApiClienteBase(IHttpClientFactory fabrica, ISessaoUtilizador? sessao = null)
{
    protected Task<ResultadoApi<T>> GetAsync<T>(string endereco) =>
        EnviarAsync<T>(() => new HttpRequestMessage(HttpMethod.Get, endereco));

    protected Task<ResultadoApi<T>> PostAsync<T>(string endereco, object? corpo) =>
        EnviarAsync<T>(() => new HttpRequestMessage(HttpMethod.Post, endereco) { Content = JsonContent.Create(corpo) });

    protected Task<ResultadoApi<T>> PutAsync<T>(string endereco, object? corpo) =>
        EnviarAsync<T>(() => new HttpRequestMessage(HttpMethod.Put, endereco) { Content = JsonContent.Create(corpo) });

    protected Task<ResultadoApi<T>> DeleteAsync<T>(string endereco) =>
        EnviarAsync<T>(() => new HttpRequestMessage(HttpMethod.Delete, endereco));

    protected async Task<ResultadoApi<T>> EnviarAsync<T>(Func<HttpRequestMessage> criarPedido)
    {
        var http = fabrica.CreateClient(ApiConfig.NomeCliente);
        try
        {
            // 1. Com sessão iniciada, o pedido leva o token de acesso.
            var token = sessao is null ? null : await sessao.ObterTokenAsync();
            using var resposta = await EnviarComTokenAsync(http, criarPedido, token);

            // 2. 401 num pedido que levava token: renova e repete UMA vez (com um pedido novo, igual).
            if (resposta.StatusCode == HttpStatusCode.Unauthorized && sessao is not null && token is not null)
            {
                var renovacao = await sessao.RenovarAsync(token);
                if (!renovacao.Sucesso)
                    return ResultadoApi<T>.Falha(renovacao.Codigo!, renovacao.Mensagem!);

                using var repetida = await EnviarComTokenAsync(http, criarPedido, await sessao.ObterTokenAsync());
                return await LerRespostaAsync<T>(repetida);
            }

            return await LerRespostaAsync<T>(resposta);
        }
        catch (HttpRequestException) { return Falha<T>(MensagensErro.SemLigacao); }
        catch (TaskCanceledException) { return Falha<T>(MensagensErro.SemResposta); }
        catch (JsonException) { return Falha<T>(MensagensErro.RespostaInvalida); }
        catch (Exception ex)
        {
            Console.WriteLine($"[ApiClienteBase] {ex}");
            return Falha<T>(MensagensErro.RespostaInvalida);
        }
    }

    // Cria o pedido a partir da receita e, se houver token, junta o header Authorization.
    private static Task<HttpResponseMessage> EnviarComTokenAsync(HttpClient http, Func<HttpRequestMessage> criarPedido, string? token)
    {
        var pedido = criarPedido();
        if (token is not null)
            pedido.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return http.SendAsync(pedido);
    }

    private static async Task<ResultadoApi<T>> LerRespostaAsync<T>(HttpResponseMessage resposta)
    {
        if (!resposta.IsSuccessStatusCode)
            return await FalhaDaRespostaAsync<T>(resposta);

        if (resposta.StatusCode == HttpStatusCode.NoContent)
            return ResultadoApi<T>.Ok(default!);

        var dados = await resposta.Content.ReadFromJsonAsync<T>();
        return ResultadoApi<T>.Ok(dados!);
    }

    private static async Task<ResultadoApi<T>> FalhaDaRespostaAsync<T>(HttpResponseMessage resposta)
    {
        ErroDaApi? erro = null;
        try { erro = await resposta.Content.ReadFromJsonAsync<ErroDaApi>(); }
        catch (Exception) { /* não era um ProblemDetails */ }

        var codigo = erro?.Codigo ?? CodigoDoStatus(resposta.StatusCode);

        var detalhe = erro?.Errors is { Count: > 0 } erros
            ? string.Join(" ", erros.Values.SelectMany(frases => frases))
            : erro?.Detail;

        return ResultadoApi<T>.Falha(codigo, MensagensErro.Traduzir(codigo, detalhe));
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

    private class ErroDaApi
    {
        public string? Codigo { get; set; }
        public string? Detail { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}