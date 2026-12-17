using System.ComponentModel.DataAnnotations;

namespace MyHotels.API.DTOs;

// "A minha reserva" (antes de confirmar). Os mesmos nomes do lado da app (RCL.API).

/// <summary>Uma linha: o alojamento com os dados ATUAIS, as datas, as unidades e o subtotal.</summary>
public record ItemReservaDto(ProdutoDto Alojamento, DateOnly CheckIn, DateOnly CheckOut, int Quantidade)
{
    public int Noites => CheckOut.DayNumber - CheckIn.DayNumber;
    public decimal Subtotal => Alojamento.PrecoBase * Noites * Quantidade;
}

/// <summary>A reserva em preparação: as linhas, o total e os avisos de ajustes.</summary>
public record MinhaReservaDto(List<ItemReservaDto> Itens, List<string> Avisos)
{
    public decimal Total => Itens.Sum(i => i.Subtotal);
}

/// <summary>O que entra no PUT /api/reserva/{produtoId}.</summary>
public class DefinirItemReservaDto
{
    /// <example>2026-12-20</example>
    public DateOnly CheckIn { get; set; }

    /// <example>2026-12-23</example>
    public DateOnly CheckOut { get; set; }

    /// <example>1</example>
    [Range(1, 999, ErrorMessage = "A quantidade tem de estar entre 1 e 999.")]
    public int Quantidade { get; set; } = 1;
}

/// <summary>Uma linha da reserva que estava no dispositivo (POST /api/reserva/sincronizar).</summary>
public class LinhaReservaDispositivoDto : DefinirItemReservaDto
{
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "O alojamento não é válido.")]
    public int ProdutoId { get; set; }
}