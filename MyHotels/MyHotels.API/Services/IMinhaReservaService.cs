using MyHotels.API.DTOs;

namespace MyHotels.API.Services;

public interface IMinhaReservaService
{
    // As linhas com os dados atuais; corrige o que deixou de ser possível (Avisos).
    Task<MinhaReservaDto> ObterAsync(string utilizadorId);

    // Põe (ou muda) um alojamento: 400 DATAS_INVALIDAS, 404, 409 ALOJAMENTO_INDISPONIVEL / DISPONIBILIDADE_INSUFICIENTE.
    Task<Resultado<bool>> DefinirAsync(string utilizadorId, int produtoId, DefinirItemReservaDto dto);

    Task RemoverAsync(string utilizadorId, int produtoId);

    // Junta a reserva do dispositivo à da conta (reconciliação, B.10).
    Task<MinhaReservaDto> SincronizarAsync(string utilizadorId, List<LinhaReservaDispositivoDto> linhas);
}