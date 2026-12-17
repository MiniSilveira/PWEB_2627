using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotels.API.Autenticacao;
using MyHotels.API.DTOs;
using MyHotels.API.Services;

namespace MyHotels.API.Controllers;

/// <summary>As reservas efetivas de quem tem sessão iniciada (só clientes).</summary>
// Sem token → 401; token de Administrador ou Funcionário → 403 (tratam as reservas na Gestão).
// O cliente vem SEMPRE do token: pedir a reserva de outro cliente dá 404.
[Route("api/reservas")]
[Authorize(Roles = Perfis.Cliente)]
public class ReservasController(IReservaService service) : ApiControllerBase
{
    // O nome de quem faz o pedido (claim do token), para o histórico.
    private string NomeUtilizador => User.FindFirst(NomesClaims.Nome)?.Value ?? "";

    /// <summary>Cria a reserva com "A minha reserva" inteira.</summary>
    /// <remarks>Alojamentos, datas, unidades e preços vêm da API, não do pedido.
    /// Se faltar disponibilidade, a linha fica com o que havia (quantidadeConfirmada).</remarks>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaDto>> Criar(CriarReservaDto dto)
    {
        var r = await service.CriarAsync(UtilizadorId, NomeUtilizador, dto);
        if (!r.Sucesso) return Erro(r);
        return CreatedAtAction(nameof(Obter), new { id = r.Valor!.Id }, r.Valor);
    }

    /// <summary>As minhas reservas: filtros, ordenação e páginas no endereço.</summary>
    /// <remarks>Exemplo: /api/reservas?estado=Paga&amp;ordem=antigas&amp;pagina=2&amp;porPagina=5</remarks>
    [HttpGet]
    public async Task<ActionResult<PaginaDto<ReservaResumoDto>>> Listar([FromQuery] FiltroReservasDto filtro) =>
        Ok(await service.ListarAsync(UtilizadorId, filtro));

    /// <summary>Uma reserva, com as linhas, a morada de faturação e o histórico.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservaDto>> Obter(int id)
    {
        var r = await service.ObterAsync(UtilizadorId, id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Pagamento simulado (2 segundos): a reserva fica à espera da confirmação do hotel.</summary>
    [HttpPost("{id:int}/pagar")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaDto>> Pagar(int id)
    {
        var r = await service.PagarAsync(UtilizadorId, NomeUtilizador, id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Cancela a reserva (só até estar paga) e devolve a disponibilidade.</summary>
    [HttpPost("{id:int}/cancelar")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaDto>> Cancelar(int id, CancelarReservaDto dto)
    {
        var r = await service.CancelarAsync(UtilizadorId, NomeUtilizador, id, dto.Motivo);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }
}