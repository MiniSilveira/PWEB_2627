using System.ComponentModel.DataAnnotations;

namespace MyHotels.API.DTOs;

/// <summary>O que se envia no POST /api/auth/entrar.</summary>
public class EntrarDto
{
    /// <example>admin@localhost.com</example>
    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    /// <example>Is3C..00</example>
    [Required(ErrorMessage = "A palavra-passe é obrigatória.")]
    public string Password { get; set; } = "";

    // Um refresh por aplicação: sair na Web não termina a sessão no telemóvel.
    /// <example>Web</example>
    [Required(ErrorMessage = "A aplicação é obrigatória.")]
    [AllowedValues("Web", "MAUI", ErrorMessage = "A aplicação tem de ser \"Web\" ou \"MAUI\".")]
    public string Aplicacao { get; set; } = "";
}