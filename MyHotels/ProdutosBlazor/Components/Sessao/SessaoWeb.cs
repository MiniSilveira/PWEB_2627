using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyHotels.RCL.API.Services;

namespace MyHotels.Cliente.Blazor.Sessao;

// A sessão na Web: tokens no cofre; o número da gaveta vem das claims do cookie.
// A renovação vem da SessaoBase (RCL.API).
public class SessaoWeb(
    AuthenticationStateProvider estadoAutenticacao,
    ArmazemSessoes armazem,
    NavigationManager navegacao,
    IAutenticacaoApi autenticacao,
    ILogger<SessaoWeb> logger) : SessaoBase(autenticacao, logger)
{
    private async Task<string?> NumeroAsync()
    {
        var estado = await estadoAutenticacao.GetAuthenticationStateAsync();
        return estado.User.FindFirst(Identidade.ClaimSessao)?.Value;
    }

    protected override async Task<SessaoGuardada?> LerAsync()
    {
        var numero = await NumeroAsync();
        return numero is null ? null : armazem.Obter(numero);
    }

    // Os tokens novos já estão no objeto do cofre (é o mesmo objeto): nada a fazer.
    protected override Task GuardarAsync(SessaoGuardada sessao) => Task.CompletedTask;

    protected override async Task ApagarAsync()
    {
        var numero = await NumeroAsync();
        if (numero is not null)
            armazem.Remover(numero);

        // Neste separador passa a não haver ninguém (o topo volta a "Entrar").
        if (estadoAutenticacao is IHostEnvironmentAuthenticationStateProvider anfitriao)
            anfitriao.SetAuthenticationState(Task.FromResult(new AuthenticationState(Identidade.Anonimo())));

        AvisarMudanca();
    }

    // O cookie só se apaga na resposta a um pedido HTTP: daí o forceLoad.
    public override Task SairAsync()
    {
        navegacao.NavigateTo("conta/sair", forceLoad: true);
        return Task.CompletedTask;
    }
}