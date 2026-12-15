using MyHotels.Cliente.Blazor.Components;
using MyHotels.RCL.API;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();