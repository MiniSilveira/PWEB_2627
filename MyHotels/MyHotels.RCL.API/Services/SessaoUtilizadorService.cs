using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

public class SessaoUtilizadorService
{
    public event Action? OnAuthStateChanged;

    public string? Token { get; private set; }
    public string? Nome { get; private set; }
    public string? Email { get; private set; }
    public string? Role { get; private set; }

    public bool EstaAutenticado => !string.IsNullOrWhiteSpace(Token);

    public void DefinirSessao(AuthResponseDto auth)
    {
        Token = auth.Token;
        Nome = string.IsNullOrWhiteSpace(auth.Nome) ? auth.Email : auth.Nome;
        Email = auth.Email;
        Role = auth.Role;
        OnAuthStateChanged?.Invoke();
    }

    public void TerminarSessao()
    {
        Token = null;
        Nome = null;
        Email = null;
        Role = null;
        OnAuthStateChanged?.Invoke();
    }
}