using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using MyHotels.Cliente.MAUI.Sessao;
using MyHotels.RCL.API;
using MyHotels.RCL.API.Services;
using MyHotels.RCL.Comum.Services;

namespace MyHotels.Cliente.MAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Android precisa do túnel: no emulador, "localhost" é o próprio emulador.
        var apiBaseUrl = ApiConfig.UsarTunel ? ApiConfig.UrlTunel : ApiConfig.UrlLocal;

        builder.Services.AdicionarServicosApiMyHotels(apiBaseUrl);
        builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

        // ---------- Aula B: a sessão no MAUI ----------
        // Um só objeto, pedido por dois nomes: a página Entrar pede SessaoMaui (para o EntrarAsync);
        // o ApiClienteBase e o TopBar pedem ISessaoUtilizador. As duas linhas dão o MESMO objeto.
        builder.Services.AddScoped<SessaoMaui>();
        builder.Services.AddScoped<ISessaoUtilizador>(sp => sp.GetRequiredService<SessaoMaui>());

        // Quem é o utilizador, para o <AuthorizeView> (na Web o ASP.NET Core já traz um; aqui é o nosso).
        builder.Services.AddScoped<AuthenticationStateProvider, EstadoAutenticacaoMaui>();
        builder.Services.AddAuthorizationCore();
        builder.Services.AddCascadingAuthenticationState();

        return builder.Build();
    }
}