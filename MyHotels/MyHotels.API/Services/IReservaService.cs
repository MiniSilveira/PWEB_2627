using MyHotels.API.DTOs;

namespace MyHotels.API.Services;

// As reservas efetivas de um cliente. O utilizador vem sempre do token (nunca do endereço).
public interface IReservaService
{
    // Cria a reserva com "A minha reserva" inteira. Desconta a disponibilidade e esvazia "A minha reserva".
    Task<Resultado<ReservaDto>> CriarAsync(string utilizadorId, string nome, CriarReservaDto dados);

    // As reservas do cliente, filtradas, ordenadas e uma página de cada vez.
    Task<PaginaDto<ReservaResumoDto>> ListarAsync(string utilizadorId, FiltroReservasDto filtro);

    // Uma reserva do cliente, completa. De outro cliente: não encontrada.
    Task<Resultado<ReservaDto>> ObterAsync(string utilizadorId, int id);

    // Pagamento simulado: AguardaPagamento → Paga (falta a loja confirmar).
    Task<Resultado<ReservaDto>> PagarAsync(string utilizadorId, string nome, int id);

    // Cancelar (só até Paga): devolve a disponibilidade.
    Task<Resultado<ReservaDto>> CancelarAsync(string utilizadorId, string nome, int id, string? motivo);
}