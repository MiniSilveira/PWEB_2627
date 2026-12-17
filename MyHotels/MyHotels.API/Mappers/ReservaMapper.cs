using MyHotels.API.DTOs;
using MyHotels.API.Entities;

namespace MyHotels.API.Mappers;

// Entidade → DTO, para as reservas efetivas. Só neste sentido: a app manda um pedido
// (CriarReservaDto) e é a API que monta a reserva.
public static class ReservaMapper
{
    // Precisa da morada, das linhas e das ações carregadas (Include).
    public static ReservaDto ToDto(this Reserva r) => new(
        r.Id, r.Numero, r.Data, r.Estado, EstadoReserva.Nome(r.Estado),
        r.NomeCliente, r.EmailCliente, r.TelemovelCliente, r.NifFaturacao,
        r.MoradaFaturacao is null ? null : MoradaParaDto(r.MoradaFaturacao),
        r.Linhas.OrderBy(l => l.Id).Select(l => l.ToDto()).ToList(),
        r.TotalSemIva, r.TotalIva, r.Total,
        r.DataPagamento, r.ReferenciaPagamento,
        r.DataDecisao, r.MotivoRejeicao,
        r.DataEnvioDocumentos, r.ReferenciaDocumentos,
        r.Acoes.OrderBy(a => a.Data).Select(a => a.ToDto()).ToList(),
        PodePagar: r.Estado == EstadoReserva.AguardaPagamento,
        PodeCancelar: EstadoReserva.ClientePodeCancelar(r.Estado));

    public static LinhaReservaDto ToDto(this LinhaReserva l) => new(
        l.ProdutoId, l.NomeAlojamento, l.DetalheAlojamento, l.RegimeNome,
        l.CheckIn, l.CheckOut, l.Noites, l.PrecoNoite, l.TaxaIva,
        l.QuantidadePedida, l.QuantidadeConfirmada, l.TotalLinha);

    public static AcaoReservaDto ToDto(this AcaoReserva a) => new(
        a.Data, a.EstadoAnterior, a.EstadoNovo, a.Descricao, a.NomeUtilizador, a.Perfil);

    // Morada ↔ MoradaDto. Nomes próprios (e não "ToDto") para não chocarem com o ContaMapper.
    public static MoradaDto MoradaParaDto(Morada m) => new()
    {
        Rua = m.Rua ?? "",
        Localidade = m.Localidade,
        Cidade = m.Cidade ?? "",
        CodigoPostal = m.CodigoPostal ?? "",
        Pais = m.Pais ?? "Portugal"
    };

    // Uma linha NOVA da tabela Moradas (cópia): a reserva não aponta para a morada da conta.
    public static Morada NovaMorada(MoradaDto d) => new()
    {
        Rua = d.Rua,
        Localidade = d.Localidade,
        Cidade = d.Cidade,
        CodigoPostal = d.CodigoPostal,
        Pais = d.Pais
    };

    public static Morada NovaMorada(Morada m) => new()
    {
        Rua = m.Rua,
        Localidade = m.Localidade,
        Cidade = m.Cidade,
        CodigoPostal = m.CodigoPostal,
        Pais = m.Pais
    };
}