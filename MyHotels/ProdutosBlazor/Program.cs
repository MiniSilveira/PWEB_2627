using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using MyHotels.Cliente.Blazor.Components;
using MyHotels.Cliente.Blazor.Sessao;
using MyHotels.RCL.API;
using MyHotels.RCL.API.Services;
using MyHotels.RCL.Comum.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(o => o.DetailedErrors = builder.Environment.IsDevelopment());

builder.Services.AdicionarServicosApiMyHotels(ApiConfig.UsarTunel ? ApiConfig.UrlTunel : ApiConfig.UrlLocal);
builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

// ---------- Aula B: a sessão na Web (padrão BFF) ----------
// Este projeto é um SERVIDOR: é ele que fala com a API e guarda os tokens; o browser só leva um cookie.

// O cofre: Singleton, um para o servidor inteiro.
builder.Services.AddSingleton<ArmazemSessoes>();

// A sessão de cada separador.
builder.Services.AddScoped<ISessaoUtilizador, SessaoWeb>();

// O cookie: só o número da gaveta e os dados do "Olá, Ana" (cifrados).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "MyHotels.Sessao";
        options.Cookie.HttpOnly = true;                           // o JavaScript não o lê
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;  // só por https
        options.Cookie.SameSite = SameSiteMode.Lax;               // não vai em pedidos de outros sites
        options.ExpireTimeSpan = TimeSpan.FromDays(7);            // o mesmo que o refresh token
        options.LoginPath = "/conta/entrar";
        options.Events.OnValidatePrincipal = async contexto =>
        {
            await ArmazemSessoes.ValidarCookieAsync(contexto);

            // Rejeitado (a sessão já não está no cofre, por exemplo depois de reiniciar o Blazor):
            // apaga o cookie órfão, para o browser deixar de o enviar.
            if (contexto.Principal is null)
                await contexto.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        };
    });
builder.Services.AddAuthorization();

// O estado de autenticação em cascata (o <AuthorizeView> e o <AuthorizeRouteView> leem-no).
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Aula B: lê o cookie (quem és). Antes do UseAntiforgery.
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

// Aula B: sair. Um endpoint normal: a resposta apaga o cookie e volta à Home.
app.MapGet("/conta/sair", async (HttpContext http, ArmazemSessoes armazem, IAutenticacaoApi autenticacao) =>
{
    var numero = http.User.FindFirst(Identidade.ClaimSessao)?.Value;
    if (numero is not null && armazem.Remover(numero) is { } sessao)
        await autenticacao.SairAsync(sessao.Tokens.RefreshToken);   // o refresh deixa de valer na API

    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.LocalRedirect("~/");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(MyHotels.RCL.Comum._Imports).Assembly,
        typeof(RCLAlojamentos._Imports).Assembly,
        typeof(RCLReservas._Imports).Assembly);

app.Run();