using System.ComponentModel.DataAnnotations;

namespace MyHotels.API.Entities;

// Cópia da Gestão (só muda o namespace): uma ação sobre uma reserva, uma linha da tabela AcoesReserva.
// Todas juntas são o histórico: quem criou, pagou, confirmou, rejeitou, cancelou... e quando.
public class AcaoReserva
{
    public int Id { get; set; }

    public int ReservaId { get; set; }
    public Reserva Reserva { get; set; } = null!;

    // Quando (UTC).
    public DateTime Data { get; set; } = DateTime.UtcNow;

    // O estado antes e depois. Na criação, EstadoAnterior é null.
    [StringLength(20)]
    public string? EstadoAnterior { get; set; }

    [StringLength(20)]
    public string EstadoNovo { get; set; } = "";

    // O que aconteceu: "Pagamento simulado (SIM-48213907).", "Rejeitada. Motivo: …".
    [StringLength(300)]
    public string Descricao { get; set; } = "";

    // Quem: o Id (SEM chave estrangeira, de propósito), o nome e o perfil nesse momento.
    [StringLength(450)]
    public string UtilizadorId { get; set; } = "";

    [StringLength(200)]
    public string NomeUtilizador { get; set; } = "";

    [StringLength(20)]
    public string Perfil { get; set; } = "";
}