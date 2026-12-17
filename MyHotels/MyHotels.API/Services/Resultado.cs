namespace MyHotels.API.Services;

public class Resultado<T>
{
    public bool Sucesso { get; private set; }
    public T? Valor { get; private set; }
    public string? Codigo { get; private set; }
    public string? Mensagem { get; private set; }
    public int? StatusErro { get; private set; }

    public static Resultado<T> Ok(T valor) => new() { Sucesso = true, Valor = valor };
    public static Resultado<T> Ok() => new() { Sucesso = true }; // Para PUT e DELETE

    public static Resultado<T> NaoEncontrado(string codigo, string mensagem) =>
        new() { Sucesso = false, Codigo = codigo, Mensagem = mensagem, StatusErro = 404 };

    public static Resultado<T> Invalido(string codigo, string mensagem) =>
        new() { Sucesso = false, Codigo = codigo, Mensagem = mensagem, StatusErro = 400 };

    public static Resultado<T> Conflito(string codigo, string mensagem) =>
        new() { Sucesso = false, Codigo = codigo, Mensagem = mensagem, StatusErro = 409 };

    // Ficha 8: não se sabe quem é (credenciais erradas, refresh que já não vale) → 401.
    public static Resultado<T> NaoAutenticado(string codigo, string mensagem) =>
        new() { Sucesso = false, Codigo = codigo, Mensagem = mensagem, StatusErro = 401 };

    // Ficha 8: sabe-se quem é, mas não pode (conta Pendente) → 403.
    public static Resultado<T> Proibido(string codigo, string mensagem) =>
        new() { Sucesso = false, Codigo = codigo, Mensagem = mensagem, StatusErro = 403 };
}