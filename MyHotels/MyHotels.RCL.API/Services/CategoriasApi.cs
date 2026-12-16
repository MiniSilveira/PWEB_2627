using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

public class CategoriasApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), ICategoriasApi
{
    public Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync() =>
        GetAsync<List<CategoriaDto>>("api/categorias");
}