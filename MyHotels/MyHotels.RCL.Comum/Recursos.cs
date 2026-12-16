namespace MyHotels.RCL.Comum;

public static class Recursos
{
    private const string Pasta = "_content/MyHotels.RCL.Comum/images/";

    public const string SemImagem = Pasta + "sem-imagem.svg";

    public static class Marca
    {
        public const string Logotipo = Pasta + "marca/logotipo.svg";
        public const string Banner = Pasta + "marca/myhotels.jpg";
    }

    public static class Icones
    {
        // "hotel" → "_content/MyHotels.RCL.Comum/images/icons/hotel.svg"
        public static string Caminho(string nome) => $"{Pasta}icons/{nome}.svg";
    }
}