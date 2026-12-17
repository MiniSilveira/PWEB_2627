using System.ComponentModel.DataAnnotations;

namespace MyHotels.API.DTOs;

/// <summary>O refresh token recebido no entrar (ou na última renovação).</summary>
public class RefreshTokenDto
{
    /// <example>cole aqui o refreshToken</example>
    [Required(ErrorMessage = "O refresh token é obrigatório.")]
    public string RefreshToken { get; set; } = "";
}