using System.Reflection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MyHotels.API.Autenticacao;
using MyHotels.API.Data;
using MyHotels.API.Erros;
using MyHotels.API.Repositories;
using MyHotels.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Serviços ----------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

// Repositories
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IModoDisponibilizacaoRepository, ModoDisponibilizacaoRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();

// Services
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IModoDisponibilizacaoService, ModoDisponibilizacaoService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();

// ---------- Ficha 8 (aula B): quem és e o que podes ----------

// 1. As opções dos tokens (secção "Jwt" do appsettings.json).
var opcoesJwt = builder.Configuration.GetSection("Jwt").Get<OpcoesJwt>()
    ?? throw new InvalidOperationException("Falta a secção 'Jwt' no appsettings.json.");
builder.Services.Configure<OpcoesJwt>(builder.Configuration.GetSection("Jwt"));

// 2. As chaves: lidas da pasta Chaves, ou criadas no primeiro arranque.
var chaves = ChavesJwt.CarregarOuCriar(Path.Combine(builder.Environment.ContentRootPath, opcoesJwt.PastaChaves));
builder.Services.AddSingleton(chaves);

// 3. Identity só com os serviços (UserManager), sem os cookies da Gestão.
builder.Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddErrorDescriber<ErrosIdentityPt>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 4. A autenticação: o JwtBearer verifica o token de cada pedido.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // As claims ficam com os nomes do token ("sub", "role").
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            // A assinatura, com a chave PÚBLICA.
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = chaves.Publica,
            // Só RS256 (recusa o truque "alg": "none").
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],

            ValidateIssuer = true,
            ValidIssuer = opcoesJwt.Emissor,
            ValidateAudience = true,
            ValidAudience = opcoesJwt.Audiencia,

            // A validade, com a tolerância do appsettings (sem isto seriam 5 minutos).
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(opcoesJwt.SegundosTolerancia),

            NameClaimType = NomesClaims.Nome,
            RoleClaimType = NomesClaims.Role
        };

        // Antes de sair um 401: diz PORQUÊ (sem token, expirado, inválido).
        options.Events = new JwtBearerEvents
        {
            OnChallenge = contexto =>
            {
                var (codigo, detalhe) = contexto.AuthenticateFailure switch
                {
                    null => (CodigosErro.NaoAutenticado,
                        "É preciso iniciar sessão: o pedido não traz o header Authorization: Bearer <token>."),
                    SecurityTokenExpiredException => (CodigosErro.TokenExpirado,
                        "O token de acesso expirou. Peça um novo com o refresh token (POST /api/auth/renovar)."),
                    _ => (CodigosErro.TokenInvalido,
                        "O token não é válido: foi alterado, não foi emitido por esta API, ou não é para esta aplicação.")
                };
                contexto.HttpContext.Items[ErrosApi.ChaveCodigo] = codigo;
                contexto.HttpContext.Items[ErrosApi.ChaveDetalhe] = detalhe;
                return Task.CompletedTask;
            }
        };
    });

// 5. A autorização ([Authorize], [Authorize(Roles = ...)]).
builder.Services.AddAuthorization();

// 6. Quem fabrica os tokens.
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IFavoritoService, FavoritoService>();
builder.Services.AddScoped<IMinhaReservaService, MinhaReservaService>();
// Aula C: as reservas efetivas (criar, listar, pagar, cancelar).
builder.Services.AddScoped<IReservaService, ReservaService>();

builder.Services.AddControllers();

// O formato único dos erros.
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = ErrosApi.Personalizar);

// CORS (em desenvolvimento aceita de qualquer lado).
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MyHotels API",
        Version = "v1",
        Description = "Categorias, alojamentos, modos de disponibilização, contas (token JWT), favoritos e reservas."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);

    // Ficha 8: o botão Authorize (cola-se o tokenAcesso, sem a palavra Bearer).
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole aqui o tokenAcesso (só o token, sem a palavra Bearer)."
    });
    // Cadeado só nos endpoints que pedem token.
    c.OperationFilter<CadeadoSwagger>();
});

var app = builder.Build();

// ---------- 2. Pipeline ----------
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors();

// Ficha 8: QUEM és (lê o token). Tem de vir ANTES do UseAuthorization.
app.UseAuthentication();

// O QUE podes ([Authorize]): sem token válido → 401; sem o role → 403.
app.UseAuthorization();

app.MapControllers();

await VerificacaoBaseDados.ExecutarAsync(app);

app.Run();