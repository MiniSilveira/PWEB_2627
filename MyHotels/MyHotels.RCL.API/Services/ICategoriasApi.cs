using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

public interface ICategoriasApi
{
    // GET /api/categorias
    Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync();
}