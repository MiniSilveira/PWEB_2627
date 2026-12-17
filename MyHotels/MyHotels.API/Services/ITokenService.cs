using MyHotels.API.Data;
using MyHotels.API.Entities;

namespace MyHotels.API.Services;

// Fabrica tokens para um utilizador já verificado. Não sabe de HTTP nem de palavras-passe.
public interface ITokenService
{
    (string Token, DateTime ExpiraEm) CriarTokenAcesso(ApplicationUser utilizador, IList<string> roles);
    string CriarRefreshToken();          // 64 bytes aleatórios (não é JWT)
    string Resumo(string refreshToken);  // SHA-256: é isto que se guarda na BD
}