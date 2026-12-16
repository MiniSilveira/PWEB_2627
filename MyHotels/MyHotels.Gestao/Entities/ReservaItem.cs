using System.ComponentModel.DataAnnotations;

namespace MyHotels.Gestao.Entities;

// Uma linha de "A minha reserva" de um cliente, antes de ser confirmada (o "carrinho").
// Não guarda o preço: é sempre o atual, lido do alojamento.
public class ReservaItem
{
    public int Id { get; set; }

    [StringLength(450)]
    public string UtilizadorId { get; set; } = "";

    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }

    // Unidades (quartos/apartamentos) deste alojamento.
    [Range(1, 999, ErrorMessage = "A quantidade tem de estar entre 1 e 999.")]
    public int Quantidade { get; set; }

    public DateTime DataAdicao { get; set; } = DateTime.UtcNow;
}