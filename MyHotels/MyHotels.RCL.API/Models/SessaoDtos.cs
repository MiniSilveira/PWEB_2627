using System.ComponentModel.DataAnnotations;

namespace MyHotels.RCL.API.Models;

// Iguais aos da API. Os dois tokens são segredos: nunca vão para o localStorage nem para o ecrã.
public record SessaoDto(string TokenAcesso, DateTime ExpiraEm, string RefreshToken, UtilizadorDto Utilizador);

public record UtilizadorDto(string Id, string Nome, string Email, List<string> Roles);

// O que vai no POST /api/auth/entrar, e o modelo do formulário Entrar (Web e MAUI).
public class EntrarDto
{
    [Required(ErrorMessage = "Escreve o email.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escreve a palavra-passe.")]
    public string Password { get; set; } = "";

    // "Web" ou "MAUI": quem preenche é a página Entrar de cada app.
    public string Aplicacao { get; set; } = "";
}