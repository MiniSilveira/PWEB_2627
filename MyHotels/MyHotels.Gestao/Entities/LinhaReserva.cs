using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyHotels.Gestao.Entities;

// Uma linha de uma reserva: um "snapshot" do alojamento NAQUELE MOMENTO
// (nome, regime, preço por noite, IVA, datas). Se o preço mudar amanhã, esta linha não muda.
public class LinhaReserva
{
    public int Id { get; set; }

    public int ReservaId { get; set; }
    public Reserva Reserva { get; set; } = null!;

    // O alojamento original. Restrict: não se apaga um alojamento com reservas (enunciado).
    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    // Cópia dos dados do alojamento.
    [StringLength(100)]
    public string NomeAlojamento { get; set; } = "";

    [StringLength(500)]
    public string? DetalheAlojamento { get; set; }

    [StringLength(100)]
    public string? RegimeNome { get; set; }

    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int Noites { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecoNoite { get; set; }

    public int TaxaIva { get; set; }

    // Aula C: o que o cliente pediu e o que havia disponível no momento.
    // Pediu 3 quartos e só havia 1: QuantidadePedida = 3, QuantidadeConfirmada = 1.
    // Sem nenhum: QuantidadeConfirmada = 0. A linha fica, para o cliente ver o que faltou.
    public int QuantidadePedida { get; set; }
    public int QuantidadeConfirmada { get; set; }

    // PrecoNoite × Noites × QuantidadeConfirmada (com IVA): só se paga o que foi confirmado.
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalLinha { get; set; }
}