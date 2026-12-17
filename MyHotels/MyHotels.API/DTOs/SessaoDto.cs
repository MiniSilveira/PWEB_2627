namespace MyHotels.API.DTOs;

// O que sai do entrar e do renovar: os dois tokens e quem entrou.
/// <summary>A sessão: os tokens e o utilizador.</summary>
public record SessaoDto(string TokenAcesso, DateTime ExpiraEm, string RefreshToken, UtilizadorDto Utilizador);

/// <summary>Quem tem a sessão iniciada.</summary>
public record UtilizadorDto(string Id, string Nome, string Email, IList<string> Roles);