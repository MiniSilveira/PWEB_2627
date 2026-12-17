using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotels.API.Autenticacao;
using MyHotels.API.DTOs;
using MyHotels.API.Services;

namespace MyHotels.API.Controllers;

[Route("api/modos-disponibilizacao")]
// Ficha 8: fechado por omissão. Criar, alterar e apagar só para Administrador ou Funcionario.
[Authorize(Roles = Perfis.Funcionarios)]
public class ModosDisponibilizacaoController(IModoDisponibilizacaoService service) : ApiControllerBase
{
    /// <summary>Lista dos modos de disponibilização (regimes).</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<ModoDisponibilizacaoDto>>> GetAll()
    {
        var lista = await service.GetAllAsync();
        return Ok(lista);
    }

    /// <summary>Devolve um modo de disponibilização pelo seu Id.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ModoDisponibilizacaoDto>> GetById(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Cria um modo de disponibilização (Administrador ou Funcionário).</summary>
    [HttpPost]
    public async Task<ActionResult<ModoDisponibilizacaoDto>> Create(CriarModoDisponibilizacaoDto dto)
    {
        var r = await service.CreateAsync(dto);
        if (!r.Sucesso) return Erro(r);
        return CreatedAtAction(nameof(GetById), new { id = r.Valor!.Id }, r.Valor);
    }

    /// <summary>Altera um modo de disponibilização (Administrador ou Funcionário).</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AtualizarModoDisponibilizacaoDto dto)
    {
        var r = await service.UpdateAsync(id, dto);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    /// <summary>Apaga um modo de disponibilização (Administrador ou Funcionário).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await service.DeleteAsync(id);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }
}