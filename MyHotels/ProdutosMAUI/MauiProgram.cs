using Microsoft.Extensions.Logging;
using MyHotels.RCL.API;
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

        // Registo do HttpClient apontando para a API (via AppConfig)
        builder.Services.AddHttpClient("MyHotelsAPI", client =>
        {
            client.BaseAddress = new Uri(AppConfig.ApiBaseUrl);
        });

        builder.Services.AddScoped<ApiLeituraService>();

        builder.Services.AddScoped(sp =>
        {
            var factory = sp.GetRequiredService<IHttpClientFactory>();
            return factory.CreateClient("MyHotelsAPI");
        });

        return builder.Build();
    }
}