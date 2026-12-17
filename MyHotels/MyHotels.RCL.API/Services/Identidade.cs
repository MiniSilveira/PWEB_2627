using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Security.Claims;
using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// O "cartão de identidade" que a app usa para se mostrar (o <AuthorizeView> lê-o).
// NÃO é o token: a app não abre nem valida o JWT; quem o valida é a API.
public static class Identidade
{
    // O número da sessão (só na Web): a chave da gaveta no cofre.
    public const string ClaimSessao = "sessao";

    public static ClaimsPrincipal Anonimo() => new(new ClaimsIdentity());

    public static ClaimsPrincipal De(UtilizadorDto utilizador, string tipoAutenticacao, string? sessao = null)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, utilizador.Id),
            new(ClaimTypes.Name, utilizador.Nome),
            new(ClaimTypes.Email, utilizador.Email)
        };
        claims.AddRange(utilizador.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
        if (sessao is not null)
            claims.Add(new Claim(ClaimSessao, sessao));

        // Com um tipo de autenticação, IsAuthenticated passa a true.
        return new ClaimsPrincipal(new ClaimsIdentity(claims, tipoAutenticacao));
    }

    // "Ana Silva" → "Ana" (para o "Olá, Ana" do topo).
    public static string PrimeiroNome(ClaimsPrincipal utilizador) =>
        (utilizador.Identity?.Name ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
}