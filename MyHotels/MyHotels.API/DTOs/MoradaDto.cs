using System.ComponentModel.DataAnnotations;

namespace MyHotels.API.DTOs;

/// <summary>Uma morada.</summary>
public class MoradaDto
{
    /// <example>Rua da Sofia, 12</example>
    [Required(ErrorMessage = "A rua é obrigatória.")]
    [StringLength(100)]
    public string Rua { get; set; } = "";

    /// <example>Santa Cruz</example>
    [StringLength(100)]
    public string? Localidade { get; set; }

    /// <example>Coimbra</example>
    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(100)]
    public string Cidade { get; set; } = "";

    /// <example>3000-123</example>
    [Required(ErrorMessage = "O código postal é obrigatório.")]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
    public string CodigoPostal { get; set; } = "";

    /// <example>Portugal</example>
    [StringLength(100)]
    public string Pais { get; set; } = "Portugal";
}