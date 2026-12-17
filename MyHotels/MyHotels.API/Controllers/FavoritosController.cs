using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotels.API.Autenticacao;
using MyHotels.API.DTOs;
using MyHotels.API.Services;

namespace MyHotels.API.Controllers;

/// <summary>Os favoritos de quem tem a sessão iniciada (só clientes).</summary>
[Route("api/favoritos")]
[Authorize(Roles = Perfis.Cliente)]
public class FavoritosController(IFavoritoService service) : ApiControllerBase
{
    /// <summary>Os meus favoritos, os mais recentes primeiro.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ProdutoDto>>> Obter() =>
        Ok(await service.ObterAsync(UtilizadorId));

    /// <summary>Marca um alojamento como favorito (PUT: repetir dá o mesmo resultado).</summary>
    [HttpPut("{produtoId:int}")]
    public async Task<IActionResult> Adicionar(int produtoId)
    {
        var r = await service.AdicionarAsync(UtilizadorId, produtoId);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    /// <summary>Tira um alojamento dos favoritos.</summary>
    [HttpDelete("{produtoId:int}")]
    public async Task<IActionResult> Remover(int produtoId)
    {
        await service.RemoverAsync(UtilizadorId, produtoId);
        return NoContent();
    }

    /// <summary>Junta aos meus favoritos os do dispositivo (por exemplo [1, 3]).</summary>
    [HttpPost("sincronizar")]
    public async Task<ActionResult<List<ProdutoDto>>> Sincronizar(List<int> dto) =>
        Ok(await service.SincronizarAsync(UtilizadorId, dto));
}