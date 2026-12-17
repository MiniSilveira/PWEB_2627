using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotels.API.Autenticacao;
using MyHotels.API.DTOs;
using MyHotels.API.Services;

namespace MyHotels.API.Controllers;

[Route("api/produtos")]
// Ficha 8: fechado por omissão. Criar, alterar e apagar só para Administrador ou Funcionario.
[Authorize(Roles = Perfis.Funcionarios)]
public class ProdutosController(IProdutoService service) : ApiControllerBase
{
    /// <summary>Lista de alojamentos. Pode ser filtrada por categoria ou texto.</summary>
    [HttpGet]
    [AllowAnonymous]   // o catálogo é público
    public async Task<ActionResult<List<ProdutoDto>>> GetAll(
        [FromQuery] int? categoriaId,
        [FromQuery] string? pesquisa)
    {
        var lista = await service.GetAllAsync(categoriaId, pesquisa);
        return Ok(lista);
    }

    /// <summary>Devolve um alojamento pelo seu Id.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProdutoDto>> GetById(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Cria um alojamento (Administrador ou Funcionário).</summary>
    [HttpPost]
    public async Task<ActionResult<ProdutoDto>> Create(CriarProdutoDto dto)
    {
        var r = await service.CreateAsync(dto);
        if (!r.Sucesso) return Erro(r);
        return CreatedAtAction(nameof(GetById), new { id = r.Valor!.Id }, r.Valor);
    }

    /// <summary>Altera um alojamento (Administrador ou Funcionário).</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AtualizarProdutoDto dto)
    {
        var r = await service.UpdateAsync(id, dto);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    /// <summary>Apaga um alojamento (Administrador ou Funcionário).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await service.DeleteAsync(id);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }
}