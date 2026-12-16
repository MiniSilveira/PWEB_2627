using System.ComponentModel.DataAnnotations;

namespace MyHotels.Gestao.Entities;

// Um alojamento marcado como favorito por um cliente. Chave: o par (UtilizadorId, ProdutoId).
public class Favorito
{
    [StringLength(450)]
    public string UtilizadorId { get; set; } = "";

    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    public DateTime DataAdicao { get; set; } = DateTime.UtcNow;
}