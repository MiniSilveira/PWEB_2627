using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotels.API.Autenticacao;
using MyHotels.API.DTOs;
using MyHotels.API.Services;

namespace MyHotels.API.Controllers;

/// <summary>"A minha reserva" (antes de confirmar) de quem tem a sessão iniciada (só clientes).</summary>
[Route("api/reserva")]
[Authorize(Roles = Perfis.Cliente)]
public class MinhaReservaController(IMinhaReservaService service) : ApiControllerBase
{
    /// <summary>A minha reserva, com preços e disponibilidade atuais (ajustes em "avisos").</summary>
    [HttpGet]
    public async Task<ActionResult<MinhaReservaDto>> Obter() =>
        Ok(await service.ObterAsync(UtilizadorId));

    /// <summary>Põe (ou muda) um alojamento: datas e unidades.</summary>
    [HttpPut("{produtoId:int}")]
    public async Task<IActionResult> Definir(int produtoId, DefinirItemReservaDto dto)
    {
        var r = await service.DefinirAsync(UtilizadorId, produtoId, dto);
        if (!r.Sucesso) return Erro(r);   // 400, 404 ou 409
        return NoContent();
    }

    /// <summary>Tira um alojamento da reserva.</summary>
    [HttpDelete("{produtoId:int}")]
    public async Task<IActionResult> Remover(int produtoId)
    {
        await service.RemoverAsync(UtilizadorId, produtoId);
        return NoContent();
    }

    /// <summary>Junta a reserva do dispositivo à da conta (mesmas datas: soma; datas diferentes: fica a do dispositivo).</summary>
    [HttpPost("sincronizar")]
    public async Task<ActionResult<MinhaReservaDto>> Sincronizar(List<LinhaReservaDispositivoDto> dto) =>
        Ok(await service.SincronizarAsync(UtilizadorId, dto));
}