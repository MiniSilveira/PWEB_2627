using System.ComponentModel.DataAnnotations;
using MyHotels.API.Data;

namespace MyHotels.API.DTOs;

// Um cliente novo. NÃO traz role nem estado: decide a API (senão bastava mandar "role": "Administrador").
/// <summary>O que se envia no POST /api/auth/registar.</summary>
public class RegistarDto
{
    /// <example>Ana Silva</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100)]
    public string Nome { get; set; } = "";

    /// <example>ana@exemplo.pt</example>
    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    /// <example>Hotel.2026</example>
    [Required(ErrorMessage = "A palavra-passe é obrigatória.")]
    public string Password { get; set; } = "";

    /// <example>912345678</example>
    [Required(ErrorMessage = "O telemóvel é obrigatório.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel deve ter 9 dígitos e começar com '9'.")]
    public string Telemovel { get; set; } = "";

    /// <example>123456789</example>
    [validarNIF(ErrorMessage = "O NIF é inválido.")]
    public long? NIF { get; set; }

    /// <summary>A morada (obrigatória: é a morada de faturação por omissão).</summary>
    [Required(ErrorMessage = "A morada é obrigatória.")]
    public MoradaDto? Morada { get; set; }
}