using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

public interface IAlojamentosApi
{
    // GET /api/alojamentos?categoriaId=..&pesquisa=..  (categoriaId 0 ou null = todos)
    Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync(int? categoriaId = null, string? pesquisa = null);

    // GET /api/alojamentos/{id}
    Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id);
}