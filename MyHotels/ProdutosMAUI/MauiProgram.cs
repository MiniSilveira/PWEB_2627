using Microsoft.Extensions.Logging;
using MyHotels.RCL.API;
using MyHotels.RCL.API.Services;
using MyHotels.RCL.Comum.Services;
using ProdutosMAUI;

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

        return builder.Build();
    }
}