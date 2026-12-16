using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;
using MyHotels.RCL.API.Services;

namespace MyHotels.RCL.API;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AdicionarServicosApiMyHotels(this IServiceCollection services, string baseUrl)
    {
        services.AddSingleton(new ApiConfig { BaseUrl = baseUrl });
        services.AddScoped<SessaoUtilizadorService>();

        // HttpClient com nome: endereço, header do Dev Tunnel e 15 s de timeout.
        var cliente = services.AddHttpClient(ApiConfig.NomeCliente, c =>
        {
            c.BaseAddress = new Uri(baseUrl);
            c.DefaultRequestHeaders.Add(ApiConfig.DevTunnelHeader, "true");
            c.Timeout = TimeSpan.FromSeconds(15);
        });
#if DEBUG
        // Em desenvolvimento aceita o certificado local (emulador Android: 10.0.2.2).
        cliente.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        });
#endif

        // Serviços novos (A.4): as páginas pedem estas interfaces.
        services.AddScoped<ICategoriasApi, CategoriasApi>();
        services.AddScoped<IAlojamentosApi, AlojamentosApi>();
        // Estado do visitante (A.6): localStorage, favoritos e "A minha reserva".
        // Scoped: na Web, um por separador; no MAUI, um para a app.
        services.AddScoped<IArmazenamentoLocal, ArmazenamentoLocal>();
        services.AddScoped<IFavoritosEstado, FavoritosLocais>();
        services.AddScoped<IReservaEstado, ReservaLocal>();

        // Serviços antigos: continuam a receber um HttpClient, agora vindo da fábrica.
        // O Auth muda na aula B; as Reservas na aula C.
        services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient(ApiConfig.NomeCliente));
        services.AddScoped<IAuthApiService, AuthApiService>();
        services.AddScoped<IReservasApiService, ReservasApiService>();

        return services;
    }
}