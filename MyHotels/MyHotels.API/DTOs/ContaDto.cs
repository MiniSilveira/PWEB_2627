using System.ComponentModel.DataAnnotations;
using MyHotels.API.Data;

namespace MyHotels.API.DTOs;

/// <summary>A conta de quem tem a sessão iniciada (GET /api/auth/me).</summary>
public record ContaDto(string Id, string Email, string? Nome, string? Telemovel,
    long? NIF, MoradaDto? Morada, IList<string> Roles);

// Sem id: a conta a alterar é sempre a do token.
/// <summary>O que se envia no PUT /api/auth/me.</summary>
public class AtualizarContaDto
{
    /// <example>Ana Silva</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100)]
    public string Nome { get; set; } = "";

    /// <example>912345678</example>
    [Required(ErrorMessage = "O telemóvel é obrigatório.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel deve ter 9 dígitos e começar com '9'.")]
    public string Telemovel { get; set; } = "";

    /// <example>123456789</example>
    [validarNIF(ErrorMessage = "O NIF é inválido.")]
    public long? NIF { get; set; }

    [Required(ErrorMessage = "A morada é obrigatória.")]
    public MoradaDto? Morada { get; set; }
}