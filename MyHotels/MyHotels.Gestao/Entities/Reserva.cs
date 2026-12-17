using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyHotels.Gestao.Entities;

// Uma reserva efetiva: um documento. Guarda uma "fotografia" do momento:
// nome, NIF, morada de faturação e totais. Se os preços mudarem, a reserva não muda.
public class Reserva
{
    public int Id { get; set; }

    // O número que o cliente vê: MH-2026-000123 (único).
    [StringLength(20)]
    public string Numero { get; set; } = "";

    [StringLength(450)]
    public string UtilizadorId { get; set; } = "";

    public DateTime Data { get; set; } = DateTime.UtcNow;

    // Um dos valores de EstadoReserva.
    [StringLength(20)]
    public string Estado { get; set; } = EstadoReserva.AguardaPagamento;

    // Cópias do momento da reserva.
    [StringLength(200)]
    public string NomeCliente { get; set; } = "";

    // Aula C: os contactos do cliente no momento da reserva (cópias).
    [StringLength(256)]
    public string EmailCliente { get; set; } = "";

    [StringLength(20)]
    public string? TelemovelCliente { get; set; }

    public long? NifFaturacao { get; set; }

    // Morada de faturação: uma linha NOVA em Moradas (cópia), não a da conta.
    public int? MoradaFaturacaoId { get; set; }
    public Morada? MoradaFaturacao { get; set; }

    // Totais. Os preços já incluem IVA: Total = TotalSemIva + TotalIva.
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalSemIva { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalIva { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    // Pagamento simulado (aula C).
    public DateTime? DataPagamento { get; set; }

    [StringLength(50)]
    public string? ReferenciaPagamento { get; set; }

    // Gestão: confirmar/rejeitar e envio (simulado) dos documentos.
    public DateTime? DataDecisao { get; set; }

    [StringLength(300)]
    public string? MotivoRejeicao { get; set; }

    public DateTime? DataEnvioDocumentos { get; set; }

    // Aula C: a referência (fictícia) dos documentos enviados: DOC-…
    [StringLength(30)]
    public string? ReferenciaDocumentos { get; set; }

    public ICollection<LinhaReserva> Linhas { get; set; } = [];

    // Aula C: o histórico (quem fez o quê, e quando).
    public ICollection<AcaoReserva> Acoes { get; set; } = [];
}