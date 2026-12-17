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
        // Aula B: os pedidos de /api/auth (entrar, renovar, sair). A sessão regista-a cada app.
        services.AddScoped<IAutenticacaoApi, AutenticacaoApi>();
        // Aula B: a minha conta (com token: a ISessaoUtilizador é registada por cada app).
        services.AddScoped<IContaApi, ContaApi>();
        // Estado do visitante (A.6): localStorage, favoritos e "A minha reserva".
        // Scoped: na Web, um por separador; no MAUI, um para a app.
        services.AddScoped<IArmazenamentoLocal, ArmazenamentoLocal>();
        // Aula B: as classes locais continuam, mas agora são usadas pelos estados (não pelos componentes).
        services.AddScoped<FavoritosLocais>();
        services.AddScoped<ReservaLocal>();
        services.AddScoped<IFavoritosApi, FavoritosApi>();
        services.AddScoped<IReservaApi, ReservaApi>();
        // Os componentes pedem as interfaces: o estado escolhe dispositivo ou conta.
        services.AddScoped<IFavoritosEstado, FavoritosEstado>();
        services.AddScoped<IReservaEstado, ReservaEstado>();

        // Serviços antigos: continuam a receber um HttpClient, agora vindo da fábrica.
        // O Auth muda na aula B; as Reservas na aula C.
        services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient(ApiConfig.NomeCliente));
        
        return services;
    }
}