namespace MyHotels.API.Autenticacao;

// A secção "Jwt" do appsettings.json, lida para um objeto.
public class OpcoesJwt
{
    public string Emissor { get; set; } = "";       // claim "iss"
    public string Audiencia { get; set; } = "";     // claim "aud"
    public int MinutosAcesso { get; set; } = 5;     // curto: um JWT não se "desliga"
    public int DiasRefresh { get; set; } = 7;
    public int SegundosTolerancia { get; set; } = 30; // ClockSkew (sem isto: 5 minutos!)
    public string PastaChaves { get; set; } = "Chaves";
}