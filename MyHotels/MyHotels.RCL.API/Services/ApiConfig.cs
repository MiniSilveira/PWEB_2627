using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace MyHotels.RCL.API.Services;

public class ApiConfig
{
    public const string NomeCliente = "MyHotelsAPI";
    public const string DevTunnelHeader = "X-Tunnel-Skip-AntiPhishing-Page";

    // ---- Endereços da API (num só sítio, para as duas apps) ----
    // true: Web, Windows e Android usam o Dev Tunnel (obrigatório no emulador Android).
    public const bool UsarTunel = false;

    // O endereço do teu Dev Tunnel (persistente: não muda).
    public const string UrlTunel = "https://7jlvwtv8-7294.eun1.devtunnels.ms/";

    // Sem túnel: o PC (Web e Windows Machine).
    public const string UrlLocal = "https://localhost:7294/";

    public string BaseUrl { get; set; } = UrlLocal;
}