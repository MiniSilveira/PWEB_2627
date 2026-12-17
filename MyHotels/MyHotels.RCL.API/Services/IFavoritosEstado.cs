using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Favoritos partilhados por toda a app (♡ dos cartões, contador do topo, página Favoritos).
// Hoje no dispositivo; na aula B, na conta, sem mudar os componentes.
public interface IFavoritosEstado
{
    event Action? Mudou;
    int Total { get; }

    Task CarregarAsync();
    bool EFavorito(int alojamentoId);

    // Marca ou desmarca. Devolve true se ficou favorito.
    Task<ResultadoApi<bool>> AlternarAsync(int alojamentoId);

    // Os alojamentos favoritos, com os dados atuais da API.
    Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync();
}