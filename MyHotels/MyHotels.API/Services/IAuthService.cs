using MyHotels.API.DTOs;

namespace MyHotels.API.Services;

public interface IAuthService
{
    Task<Resultado<ContaDto>> RegistarAsync(RegistarDto dto);        // 400 PASSWORD_FRACA, 409 EMAIL_REPETIDO
    Task<Resultado<SessaoDto>> EntrarAsync(EntrarDto dto);           // 401 CREDENCIAIS_INVALIDAS, 403 CONTA_PENDENTE
    Task<Resultado<SessaoDto>> RenovarAsync(string refreshToken);    // 401 SESSAO_EXPIRADA, 403 CONTA_PENDENTE
    Task SairAsync(string refreshToken);                             // nunca falha
    Task<Resultado<ContaDto>> ObterContaAsync(string utilizadorId);  // 404 CONTA_NAO_ENCONTRADA
    Task<Resultado<bool>> AtualizarContaAsync(string utilizadorId, AtualizarContaDto dto);
}