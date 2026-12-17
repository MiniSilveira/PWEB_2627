namespace MyHotels.API.Autenticacao;

// Os nomes curtos do padrão JWT (os que se veem no jwt.io).
public static class NomesClaims
{
    public const string Id = "sub";
    public const string Email = "email";
    public const string Nome = "name";
    public const string Role = "role";
    public const string IdToken = "jti";
}