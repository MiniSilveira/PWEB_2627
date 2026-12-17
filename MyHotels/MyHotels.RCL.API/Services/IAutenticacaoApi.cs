using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Os pedidos que abrem, renovam e fecham sessões. Nenhum leva token de acesso.
public interface IAutenticacaoApi
{
    Task<ResultadoApi<SessaoDto>> EntrarAsync(EntrarDto dados);
    Task<ResultadoApi<SessaoDto>> RenovarAsync(string refreshToken);
    Task<ResultadoApi> SairAsync(string refreshToken);

    // POST /api/auth/registar: cria a conta de cliente (depois, o cliente entra).
    Task<ResultadoApi> RegistarAsync(RegistarDto dados);
}