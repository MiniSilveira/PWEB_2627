using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

public interface IReservasApiService
{
    Task<List<ReservaDto>> ObterMinhasReservasAsync();
    Task<(bool Sucesso, string? Erro)> SubmeterReservaAsync(CriarReservaRequestDto request);
}