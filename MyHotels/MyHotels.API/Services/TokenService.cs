using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MyHotels.API.Autenticacao;
using MyHotels.API.Data;
using MyHotels.API.Entities;

namespace MyHotels.API.Services;

// O único sítio onde a chave privada é usada.
public class TokenService(ChavesJwt chaves, IOptions<OpcoesJwt> opcoes) : ITokenService
{
    private readonly OpcoesJwt jwt = opcoes.Value;

    public (string Token, DateTime ExpiraEm) CriarTokenAcesso(ApplicationUser utilizador, IList<string> roles)
    {
        var agora = DateTime.UtcNow;
        var expiraEm = agora.AddMinutes(jwt.MinutosAcesso);

        var nome = string.IsNullOrWhiteSpace(utilizador.Nome) ? utilizador.Email ?? "" : utilizador.Nome;

        // As claims: assinadas, NÃO cifradas. Nunca pôr segredos (palavra-passe, NIF, morada).
        var claims = new List<Claim>
        {
            new(NomesClaims.Id, utilizador.Id),
            new(NomesClaims.Email, utilizador.Email ?? ""),
            new(NomesClaims.Nome, nome),
            new(NomesClaims.IdToken, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(NomesClaims.Role, role)));

        var descricao = new SecurityTokenDescriptor
        {
            Issuer = jwt.Emissor,          // "iss"
            Audience = jwt.Audiencia,      // "aud"
            Subject = new ClaimsIdentity(claims),
            IssuedAt = agora,              // "iat"
            NotBefore = agora,             // "nbf"
            Expires = expiraEm,            // "exp"
            SigningCredentials = new SigningCredentials(chaves.Privada, SecurityAlgorithms.RsaSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(descricao), expiraEm);
    }

    public string CriarRefreshToken() =>
        Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

    public string Resumo(string refreshToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
}