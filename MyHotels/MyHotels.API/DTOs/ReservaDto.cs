using System.ComponentModel.DataAnnotations;
using MyHotels.API.Data;

namespace MyHotels.API.DTOs;

// ---------- Ficha 8 (aula C): as reservas efetivas ----------

// O que a app manda para reservar (POST /api/reservas). Repara no que NÃO vem: alojamentos,
// datas, unidades e preços. Vêm de "A minha reserva" guardada na API e da tabela Produtos.
public class CriarReservaDto : IValidatableObject
{
    // A morada de faturação. null: a da conta.
    public MoradaDto? MoradaFaturacao { get; set; }

    // O NIF para a fatura. null: consumidor final.
    public long? Nif { get; set; }

    // O telemóvel de contacto. null: o da conta.
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string? Telemovel { get; set; }

    // O NIF é opcional, mas, se vier, tem de ser válido (o validarNIF diz "obrigatório" com null).
    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (Nif is null)
            yield break;

        var resultado = new validarNIF().GetValidationResult(Nif, contexto);
        if (resultado != ValidationResult.Success)
            yield return new ValidationResult(resultado!.ErrorMessage, [nameof(Nif)]);
    }
}

// Filtros, ordenação e página de "As minhas reservas": /api/reservas?estado=Paga&ordem=antigas&pagina=2&porPagina=5
public class FiltroReservasDto
{
    // Um dos estados de EstadoReserva. Vazio: todos.
    public string? Estado { get; set; }

    // Desde / até (inclusive), pela data em que a reserva foi feita.
    public DateTime? De { get; set; }
    public DateTime? Ate { get; set; }

    // "recentes" (por omissão), "antigas", "maior" (total) ou "menor".
    public string? Ordem { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A página começa em 1.")]
    public int Pagina { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "Cada página tem de 1 a 50 reservas.")]
    public int PorPagina { get; set; } = 10;
}

// O pedido para cancelar: o motivo é opcional.
public class CancelarReservaDto
{
    [StringLength(200, ErrorMessage = "O motivo tem no máximo 200 carateres.")]
    public string? Motivo { get; set; }
}

// Uma página de resultados: os itens desta página e o total de todas.
public record PaginaDto<T>(List<T> Itens, int Total, int Pagina, int PorPagina)
{
    public int Paginas => (Total + PorPagina - 1) / PorPagina;
}

// Uma linha de "As minhas reservas".
public record ReservaResumoDto(int Id, string Numero, DateTime Data, string Estado, string EstadoNome,
    int Alojamentos, DateOnly? PrimeiroCheckIn, bool Incompleta, decimal Total);

// Uma linha da reserva: a cópia do alojamento, as datas, o pedido e o confirmado.
public record LinhaReservaDto(int ProdutoId, string Nome, string? Detalhe, string? Regime,
    DateOnly CheckIn, DateOnly CheckOut, int Noites, decimal PrecoNoite, int TaxaIva,
    int QuantidadePedida, int QuantidadeConfirmada, decimal TotalLinha);

// Uma ação do histórico.
public record AcaoReservaDto(DateTime Data, string? EstadoAnterior, string EstadoNovo, string Descricao,
    string NomeUtilizador, string Perfil);

// A reserva completa. PodePagar e PodeCancelar: a API diz à app que botões mostrar (regra num só sítio).
public record ReservaDto(int Id, string Numero, DateTime Data, string Estado, string EstadoNome,
    string NomeCliente, string EmailCliente, string? TelemovelCliente, long? Nif,
    MoradaDto? MoradaFaturacao, List<LinhaReservaDto> Linhas,
    decimal TotalSemIva, decimal TotalIva, decimal Total,
    DateTime? DataPagamento, string? ReferenciaPagamento,
    DateTime? DataDecisao, string? MotivoRejeicao,
    DateTime? DataEnvioDocumentos, string? ReferenciaDocumentos,
    List<AcaoReservaDto> Acoes, bool PodePagar, bool PodeCancelar);