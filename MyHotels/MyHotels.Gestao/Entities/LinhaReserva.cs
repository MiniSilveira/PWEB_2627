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

    public int Quantidade { get; set; }

    // PrecoNoite × Noites × Quantidade (com IVA).
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalLinha { get; set; }
}