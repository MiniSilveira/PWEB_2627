using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyHotels.API.Autenticacao;
using MyHotels.API.Data;
using MyHotels.API.DTOs;
using MyHotels.API.Erros;
using MyHotels.API.Mappers;

namespace MyHotels.API.Services;

// Contas e sessões. Os refresh tokens ficam em AspNetUserTokens (já existe: sem migration),
// duas linhas por utilizador e aplicação:
//   LoginProvider | Name                   | Value
//   MyHotels.API  | RefreshToken:Web       | 9F2C…E1   ← o RESUMO (hash), nunca o token
//   MyHotels.API  | RefreshTokenExpira:Web | 2026-12-23T18:00:00.0000000Z
public class AuthService(
    UserManager<ApplicationUser> userManager,
    AppDbContext db,
    ITokenService tokens,
    IOptions<OpcoesJwt> opcoes,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly OpcoesJwt jwt = opcoes.Value;

    private const string Fornecedor = "MyHotels.API";
    private const string PrefixoRefresh = "RefreshToken:";
    private static string NomeRefresh(string aplicacao) => PrefixoRefresh + aplicacao;
    private static string NomeExpira(string aplicacao) => "RefreshTokenExpira:" + aplicacao;

    // ---------- Registar ----------
    public async Task<Resultado<ContaDto>> RegistarAsync(RegistarDto dto)
    {
        if (await userManager.FindByEmailAsync(dto.Email) is not null)
            return Resultado<ContaDto>.Conflito(CodigosErro.EmailRepetido, $"Já existe uma conta com o email {dto.Email}.");

        // Regra de negócio do MyHotels: o cliente fica logo Activo (os funcionários é que ficam Pendentes).
        var utilizador = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Nome = dto.Nome.Trim(),
            PhoneNumber = dto.Telemovel,
            NIF = dto.NIF,
            morada = dto.Morada!.ToEntity(),
            Estado = EstadoUtilizador.Activo,
            EmailConfirmed = true
        };

        // Verifica as regras da palavra-passe e guarda só o HASH.
        var criado = await userManager.CreateAsync(utilizador, dto.Password);
        if (!criado.Succeeded)
            return Resultado<ContaDto>.Invalido(CodigosErro.PasswordFraca,
                string.Join(" ", criado.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(utilizador, Perfis.Cliente);
        logger.LogInformation("Cliente registado: {Email}", utilizador.Email);

        return Resultado<ContaDto>.Ok(utilizador.ToDto([Perfis.Cliente]));
    }

    // ---------- Entrar ----------
    public async Task<Resultado<SessaoDto>> EntrarAsync(EntrarDto dto)
    {
        // Email inexistente e palavra-passe errada dão a MESMA resposta (não revela que emails têm conta).
        var utilizador = await userManager.FindByEmailAsync(dto.Email);
        if (utilizador is null || !await userManager.CheckPasswordAsync(utilizador, dto.Password))
            return Resultado<SessaoDto>.NaoAutenticado(CodigosErro.CredenciaisInvalidas, "O email ou a palavra-passe não estão certos.");

        if (utilizador.Estado != EstadoUtilizador.Activo)
            return Resultado<SessaoDto>.Proibido(CodigosErro.ContaPendente, "A sua conta não está ativa.");

        logger.LogInformation("Sessão iniciada: {Email} ({Aplicacao})", utilizador.Email, dto.Aplicacao);
        return Resultado<SessaoDto>.Ok(await EmitirAsync(utilizador, dto.Aplicacao));
    }

    // ---------- Renovar ----------
    // O único momento em que a API volta a ler a conta: se foi suspensa, não sai token novo.
    public async Task<Resultado<SessaoDto>> RenovarAsync(string refreshToken)
    {
        var encontrado = await ProcurarAsync(refreshToken);
        if (encontrado is null)
            return SessaoExpirada();   // inventado, já usado, ou a sessão terminou

        var (utilizador, aplicacao) = encontrado.Value;

        var expiraTexto = await userManager.GetAuthenticationTokenAsync(utilizador, Fornecedor, NomeExpira(aplicacao));
        var dentroDaValidade = DateTime.TryParse(expiraTexto, CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind, out var expiraEm) && expiraEm > DateTime.UtcNow;
        if (!dentroDaValidade)
        {
            await ApagarAsync(utilizador, aplicacao);
            return SessaoExpirada();
        }

        if (utilizador.Estado != EstadoUtilizador.Activo)
        {
            await ApagarAsync(utilizador, aplicacao);
            return Resultado<SessaoDto>.Proibido(CodigosErro.ContaPendente, "A sua conta foi suspensa.");
        }

        // Par novo: o refresh antigo é escrito por cima (rotação) e deixa de servir.
        logger.LogInformation("Tokens renovados: {Email} ({Aplicacao})", utilizador.Email, aplicacao);
        return Resultado<SessaoDto>.Ok(await EmitirAsync(utilizador, aplicacao));
    }

    // ---------- Sair ----------
    public async Task SairAsync(string refreshToken)
    {
        var encontrado = await ProcurarAsync(refreshToken);
        if (encontrado is not null)
        {
            var (utilizador, aplicacao) = encontrado.Value;
            await ApagarAsync(utilizador, aplicacao);
            logger.LogInformation("Sessão terminada: {Email} ({Aplicacao})", utilizador.Email, aplicacao);
        }
    }

    // ---------- A minha conta ----------
    public async Task<Resultado<ContaDto>> ObterContaAsync(string utilizadorId)
    {
        var utilizador = await userManager.Users.Include(u => u.morada).FirstOrDefaultAsync(u => u.Id == utilizadorId);
        if (utilizador is null)
            return Resultado<ContaDto>.NaoEncontrado(CodigosErro.ContaNaoEncontrada, "A conta já não existe.");

        return Resultado<ContaDto>.Ok(utilizador.ToDto(await userManager.GetRolesAsync(utilizador)));
    }

    public async Task<Resultado<bool>> AtualizarContaAsync(string utilizadorId, AtualizarContaDto dto)
    {
        var utilizador = await userManager.Users.Include(u => u.morada).FirstOrDefaultAsync(u => u.Id == utilizadorId);
        if (utilizador is null)
            return Resultado<bool>.NaoEncontrado(CodigosErro.ContaNaoEncontrada, "A conta já não existe.");

        utilizador.Nome = dto.Nome.Trim();
        utilizador.PhoneNumber = dto.Telemovel;
        utilizador.NIF = dto.NIF;
        utilizador.morada = utilizador.morada is null ? dto.Morada!.ToEntity() : dto.Morada!.AplicarEm(utilizador.morada);

        var gravado = await userManager.UpdateAsync(utilizador);
        if (!gravado.Succeeded)
            return Resultado<bool>.Conflito(CodigosErro.GravacaoRecusada, string.Join(" ", gravado.Errors.Select(e => e.Description)));

        return Resultado<bool>.Ok();
    }

    // ---------- Ajudantes ----------
    private async Task<SessaoDto> EmitirAsync(ApplicationUser utilizador, string aplicacao)
    {
        var roles = await userManager.GetRolesAsync(utilizador);
        var (tokenAcesso, expiraEm) = tokens.CriarTokenAcesso(utilizador, roles);

        var refreshToken = tokens.CriarRefreshToken();
        await userManager.SetAuthenticationTokenAsync(utilizador, Fornecedor, NomeRefresh(aplicacao), tokens.Resumo(refreshToken));
        await userManager.SetAuthenticationTokenAsync(utilizador, Fornecedor, NomeExpira(aplicacao),
            DateTime.UtcNow.AddDays(jwt.DiasRefresh).ToString("O", CultureInfo.InvariantCulture));

        // O refresh sai daqui uma única vez: na BD só fica o resumo.
        var quem = new UtilizadorDto(utilizador.Id, utilizador.NomeParaMostrar(), utilizador.Email ?? "", roles);
        return new SessaoDto(tokenAcesso, expiraEm, refreshToken, quem);
    }

    private async Task<(ApplicationUser Utilizador, string Aplicacao)?> ProcurarAsync(string refreshToken)
    {
        var resumo = tokens.Resumo(refreshToken);

        var linha = await db.UserTokens.AsNoTracking().FirstOrDefaultAsync(t =>
            t.LoginProvider == Fornecedor && t.Name.StartsWith(PrefixoRefresh) && t.Value == resumo);
        if (linha is null)
            return null;

        var utilizador = await userManager.FindByIdAsync(linha.UserId);
        if (utilizador is null)
            return null;

        return (utilizador, linha.Name[PrefixoRefresh.Length..]);   // "RefreshToken:Web" → "Web"
    }

    private async Task ApagarAsync(ApplicationUser utilizador, string aplicacao)
    {
        await userManager.RemoveAuthenticationTokenAsync(utilizador, Fornecedor, NomeRefresh(aplicacao));
        await userManager.RemoveAuthenticationTokenAsync(utilizador, Fornecedor, NomeExpira(aplicacao));
    }

    private static Resultado<SessaoDto> SessaoExpirada() =>
        Resultado<SessaoDto>.NaoAutenticado(CodigosErro.SessaoExpirada, "A sessão terminou. É preciso entrar outra vez.");
}