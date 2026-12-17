namespace MyHotels.API.Autenticacao;

// Os roles que a Gestão cria no arranque (Inicializacao.cs).
public static class Perfis
{
    public const string Administrador = "Administrador";
    public const string Funcionario = "Funcionario";
    public const string Cliente = "Cliente";

    // No [Authorize], a vírgula quer dizer OU.
    public const string Funcionarios = Administrador + "," + Funcionario;
}