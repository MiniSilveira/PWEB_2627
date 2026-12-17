using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// "A minha conta": GET e PUT /api/auth/me. Precisa de sessão.
public interface IContaApi
{
    Task<ResultadoApi<ContaDto>> ObterAsync();
    Task<ResultadoApi> AtualizarAsync(AtualizarContaDto dados);
}