using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

public interface IAuthApiService
{
    Task<(bool Sucesso, string? Erro)> LoginAsync(LoginRequestDto request);
    Task<(bool Sucesso, string? Erro)> RegistarAsync(RegistoRequestDto request);
    void Logout();
}