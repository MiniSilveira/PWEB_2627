using MyHotels.API.DTOs;

namespace MyHotels.API.Services;

// O id do utilizador vem sempre do token (o controller passa-o).
public interface IFavoritoService
{
    Task<List<ProdutoDto>> ObterAsync(string utilizadorId);
    Task<Resultado<bool>> AdicionarAsync(string utilizadorId, int produtoId);   // marcar 2x não é erro
    Task RemoverAsync(string utilizadorId, int produtoId);                       // desmarcar o que não está não é erro
    Task<List<ProdutoDto>> SincronizarAsync(string utilizadorId, List<int> produtoIds);   // união
}