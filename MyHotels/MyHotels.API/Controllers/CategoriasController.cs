using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotels.API.Autenticacao;
using MyHotels.API.DTOs;
using MyHotels.API.Services;

namespace MyHotels.API.Controllers;

[Route("api/categorias")]
// Ficha 8: fechado por omissão. Criar, alterar e apagar só para Administrador ou Funcionario.
[Authorize(Roles = Perfis.Funcionarios)]
public class CategoriasController(ICategoriaService service) : ApiControllerBase
{
    /// <summary>Devolve a lista de todas as categorias, ordenadas pela Ordem.</summary>
    [HttpGet]
    [AllowAnonymous]   // o catálogo é público
    public async Task<ActionResult<List<CategoriaDto>>> GetAll()
    {
        var lista = await service.GetAllAsync();
        return Ok(lista);
    }

    /// <summary>Devolve uma categoria pelo seu Id.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoriaDto>> GetById(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Cria uma nova categoria (Administrador ou Funcionário).</summary>
    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Create(CriarCategoriaDto dto)
    {
        var r = await service.CreateAsync(dto);
        if (!r.Sucesso) return Erro(r);
        return CreatedAtAction(nameof(GetById), new { id = r.Valor!.Id }, r.Valor);
    }

    /// <summary>Altera uma categoria existente (Administrador ou Funcionário).</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AtualizarCategoriaDto dto)
    {
        var r = await service.UpdateAsync(id, dto);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    /// <summary>Apaga uma categoria sem alojamentos (Administrador ou Funcionário).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await service.DeleteAsync(id);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }
}