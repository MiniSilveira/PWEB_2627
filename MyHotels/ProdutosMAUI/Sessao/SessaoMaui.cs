using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using MyHotels.RCL.API.Models;
using MyHotels.RCL.API.Services;

namespace MyHotels.Cliente.MAUI.Sessao;

// A sessão no MAUI: tokens no SecureStorage (cifrados pelo sistema operativo).
// O localStorage do BlazorWebView NÃO serve: é texto simples, como num browser.
public class SessaoMaui(IAutenticacaoApi autenticacao, ILogger<SessaoMaui> logger) : SessaoBase(autenticacao, logger)
{
    private const string Chave = "myhotels.sessao";

    // Em memória, para não ir ao SecureStorage em cada pedido.
    private SessaoGuardada? atual;
    private bool jaLida;

    protected override async Task<SessaoGuardada?> LerAsync()
    {
        // Só da primeira vez: a app pode ter sido fechada com a sessão aberta.
        if (!jaLida)
        {
            jaLida = true;
            try
            {
                var json = await SecureStorage.Default.GetAsync(Chave);
                if (!string.IsNullOrEmpty(json) && JsonSerializer.Deserialize<SessaoDto>(json) is { } tokens)
                    atual = new SessaoGuardada(tokens);
            }
            catch (Exception)
            {
                atual = null;   // SecureStorage indisponível ou dados estragados: começa sem sessão
            }
        }
        return atual;
    }

    protected override async Task GuardarAsync(SessaoGuardada sessao) =>
        await SecureStorage.Default.SetAsync(Chave, JsonSerializer.Serialize(sessao.Tokens));

    protected override Task ApagarAsync()
    {
        SecureStorage.Default.Remove(Chave);
        atual = null;
        AvisarMudanca();
        return Task.CompletedTask;
    }

    // Quem entrou (para o EstadoAutenticacaoMaui), ou null.
    public async Task<UtilizadorDto?> ObterUtilizadorAsync() => (await LerAsync())?.Tokens.Utilizador;

    // Chamado pela página Entrar do MAUI.
    public async Task<ResultadoApi> EntrarAsync(EntrarDto dados)
    {
        dados.Aplicacao = "MAUI";
        var resultado = await Autenticacao.EntrarAsync(dados);
        if (!resultado.Sucesso)
            return resultado;

        atual = new SessaoGuardada(resultado.Dados!);
        jaLida = true;
        await GuardarAsync(atual);

        AvisarMudanca();   // o topo passa a "Olá, Ana"
        return ResultadoApi.Ok();
    }

    // Sair: o refresh deixa de valer na API, e os tokens saem do dispositivo.
    public override async Task SairAsync()
    {
        var sessao = await LerAsync();
        if (sessao is not null)
            await Autenticacao.SairAsync(sessao.Tokens.RefreshToken);
        await ApagarAsync();
    }
}