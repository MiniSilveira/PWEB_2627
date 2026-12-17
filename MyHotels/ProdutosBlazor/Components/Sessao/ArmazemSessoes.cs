using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using MyHotels.RCL.API.Models;
using MyHotels.RCL.API.Services;

namespace MyHotels.Cliente.Blazor.Sessao;

// O "cofre" das sessões, na memória do SERVIDOR. O número da gaveta vai no cookie;
// os tokens ficam aqui. Singleton: um cofre para o servidor inteiro.
// Limitação de propósito: é memória (reiniciar o servidor esvazia o cofre). Em produção: Redis ou BD.
public class ArmazemSessoes
{
    private readonly ConcurrentDictionary<string, SessaoGuardada> sessoes = new();

    // Gaveta nova; o número são 32 bytes aleatórios (impossível de adivinhar).
    public string Criar(SessaoDto tokens)
    {
        var numero = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        sessoes[numero] = new SessaoGuardada(tokens);
        return numero;
    }

    public SessaoGuardada? Obter(string numero) =>
        sessoes.TryGetValue(numero, out var sessao) ? sessao : null;

    public SessaoGuardada? Remover(string numero) =>
        sessoes.TryRemove(numero, out var sessao) ? sessao : null;

    // Em cada pedido HTTP com o cookie: o cookie é válido, mas a gaveta ainda existe?
    // (Se o servidor reiniciou, não existe: o cookie é rejeitado e apagado.)
    public static async Task ValidarCookieAsync(CookieValidatePrincipalContext contexto)
    {
        var numero = contexto.Principal?.FindFirst(Identidade.ClaimSessao)?.Value;
        var armazem = contexto.HttpContext.RequestServices.GetRequiredService<ArmazemSessoes>();

        if (numero is null || armazem.Obter(numero) is null)
        {
            contexto.RejectPrincipal();
            await contexto.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}