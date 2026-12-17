using Microsoft.EntityFrameworkCore;
using MyHotels.API.Data;
using MyHotels.API.DTOs;
using MyHotels.API.Entities;
using MyHotels.API.Erros;
using MyHotels.API.Mappers;

namespace MyHotels.API.Services;

// Consultas pequenas e só deste Service: fala diretamente com o AppDbContext (como o AuthService).
public class FavoritoService(AppDbContext db) : IFavoritoService
{
    public async Task<List<ProdutoDto>> ObterAsync(string utilizadorId)
    {
        var favoritos = await db.Favoritos.AsNoTracking()
            .Where(f => f.UtilizadorId == utilizadorId)
            .OrderByDescending(f => f.DataAdicao)
            .Include(f => f.Produto).ThenInclude(p => p.Categoria)
            .Include(f => f.Produto).ThenInclude(p => p.ModoDisponibilizacao)
            .ToListAsync();

        return favoritos.Select(f => f.Produto.ToDto()).ToList();
    }

    public async Task<Resultado<bool>> AdicionarAsync(string utilizadorId, int produtoId)
    {
        if (!await db.Produtos.AnyAsync(p => p.Id == produtoId))
            return Resultado<bool>.NaoEncontrado(CodigosErro.ProdutoNaoEncontrado, $"O alojamento {produtoId} não existe.");

        if (await db.Favoritos.AnyAsync(f => f.UtilizadorId == utilizadorId && f.ProdutoId == produtoId))
            return Resultado<bool>.Ok();   // já era favorito

        db.Favoritos.Add(new Favorito { UtilizadorId = utilizadorId, ProdutoId = produtoId });
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Dois pedidos iguais ao mesmo tempo: a chave (UtilizadorId, ProdutoId) recusa o segundo. Ficou favorito na mesma.
        }
        return Resultado<bool>.Ok();
    }

    public async Task RemoverAsync(string utilizadorId, int produtoId) =>
        await db.Favoritos.Where(f => f.UtilizadorId == utilizadorId && f.ProdutoId == produtoId).ExecuteDeleteAsync();

    public async Task<List<ProdutoDto>> SincronizarAsync(string utilizadorId, List<int> produtoIds)
    {
        var naConta = await db.Favoritos.Where(f => f.UtilizadorId == utilizadorId).Select(f => f.ProdutoId).ToListAsync();
        var existem = await db.Produtos.Where(p => produtoIds.Contains(p.Id)).Select(p => p.Id).ToListAsync();

        // União: os do dispositivo que existem e ainda não estão na conta.
        foreach (var id in existem.Except(naConta))
            db.Favoritos.Add(new Favorito { UtilizadorId = utilizadorId, ProdutoId = id });

        await db.SaveChangesAsync();
        return await ObterAsync(utilizadorId);
    }
}