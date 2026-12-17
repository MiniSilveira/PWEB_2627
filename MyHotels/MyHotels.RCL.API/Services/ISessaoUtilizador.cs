using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHotels.RCL.API.Services;

// A sessão do cliente, vista pelo resto da app. Uma interface, duas implementações:
//   SessaoWeb  (Blazor): tokens na memória do SERVIDOR; o browser só tem um cookie HttpOnly.
//   SessaoMaui (MAUI):   tokens no SecureStorage (Keystore, Keychain, DPAPI).
// O ApiClienteBase, os estados e os componentes só conhecem esta interface.
public interface ISessaoUtilizador
{
    // Alguém entrou ou a sessão acabou.
    event Action? Mudou;

    // O token de acesso, ou null se ninguém entrou.
    Task<string?> ObterTokenAsync();

    // A API respondeu 401 a este token: pede um par novo com o refresh token.
    Task<ResultadoApi> RenovarAsync(string tokenQueFalhou);

    Task SairAsync();
}