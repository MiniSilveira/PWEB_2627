using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MyHotels.RCL.API.Models;

// Uma morada (registo, perfil e, na aula C, a faturação). É o modelo do componente FormMorada.
public class MoradaDto
{
    [Required(ErrorMessage = "Escreve a rua e o número.")]
    [StringLength(100)]
    public string Rua { get; set; } = "";

    [StringLength(100)]
    public string? Localidade { get; set; }

    [Required(ErrorMessage = "Escreve a cidade.")]
    [StringLength(100)]
    public string Cidade { get; set; } = "";

    [Required(ErrorMessage = "Escreve o código postal.")]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal é assim: 3000-123.")]
    public string CodigoPostal { get; set; } = "";

    [StringLength(100)]
    public string Pais { get; set; } = "Portugal";
}

// POST /api/auth/registar, e o modelo do formulário Registar.
public class RegistarDto
{
    [Required(ErrorMessage = "Escreve o nome.")]
    [StringLength(100)]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Escreve o email.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escreve a palavra-passe.")]
    [MinLength(6, ErrorMessage = "A palavra-passe tem de ter pelo menos 6 carateres.")]
    public string Password { get; set; } = "";

    // Só existe no formulário: [JsonIgnore] não a deixa ir para a API.
    [Compare(nameof(Password), ErrorMessage = "As duas palavras-passe não são iguais.")]
    [JsonIgnore]
    public string ConfirmarPassword { get; set; } = "";

    [Required(ErrorMessage = "Escreve o telemóvel.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string Telemovel { get; set; } = "";

    [Required(ErrorMessage = "Escreve o NIF.")]
    [Range(100000000, 999999999, ErrorMessage = "O NIF tem 9 algarismos.")]
    public long? NIF { get; set; }

    public MoradaDto Morada { get; set; } = new();
}

// GET /api/auth/me.
public record ContaDto(string Id, string Email, string? Nome, string? Telemovel,
    long? NIF, MoradaDto? Morada, List<string> Roles);

// PUT /api/auth/me, e o modelo do formulário Perfil. Sem id: a conta é sempre a do token.
public class AtualizarContaDto
{
    [Required(ErrorMessage = "Escreve o nome.")]
    [StringLength(100)]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Escreve o telemóvel.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string Telemovel { get; set; } = "";

    [Required(ErrorMessage = "Escreve o NIF.")]
    [Range(100000000, 999999999, ErrorMessage = "O NIF tem 9 algarismos.")]
    public long? NIF { get; set; }

    public MoradaDto Morada { get; set; } = new();
}