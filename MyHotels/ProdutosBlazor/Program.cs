using MyHotels.Cliente.Blazor.Components;
using MyHotels.RCL.API;
using MyHotels.RCL.API.Services;
using MyHotels.RCL.Comum.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(o => o.DetailedErrors = builder.Environment.IsDevelopment());

builder.Services.AdicionarServicosApiMyHotels(ApiConfig.UsarTunel ? ApiConfig.UrlTunel : ApiConfig.UrlLocal);
builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(MyHotels.RCL.Comum._Imports).Assembly,
        typeof(RCLAlojamentos._Imports).Assembly,
        typeof(RCLReservas._Imports).Assembly);

app.Run();