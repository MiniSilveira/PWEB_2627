using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Components.Authorization;
using MyHotels.RCL.API.Services;

namespace MyHotels.Cliente.MAUI.Sessao;

// Quem é o utilizador, para o <AuthorizeView>. Na Web, o ASP.NET Core já tem um (lê o cookie);
// no MAUI escreve-se este: "é a Ana" se houver tokens, "ninguém" se não houver.
public class EstadoAutenticacaoMaui : AuthenticationStateProvider, IDisposable
{
    private readonly SessaoMaui sessao;

    public EstadoAutenticacaoMaui(SessaoMaui sessao)
    {
        this.sessao = sessao;
        sessao.Mudou += Avisar;   // entrou ou saiu: o <AuthorizeView> desenha-se outra vez
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var utilizador = await sessao.ObterUtilizadorAsync();
        var principal = utilizador is null ? Identidade.Anonimo() : Identidade.De(utilizador, "MAUI");
        return new AuthenticationState(principal);
    }

    private void Avisar() => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    public void Dispose() => sessao.Mudou -= Avisar;
}