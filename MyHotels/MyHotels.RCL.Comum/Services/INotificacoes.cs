namespace MyHotels.RCL.Comum.Services;

// Os quatro tipos (cada um com a sua cor e ícone).
public enum TipoNotificacao { Sucesso, Erro, Aviso, Info }

// Uma notificação: id (para fechar), tipo e texto.
public record Notificacao(Guid Id, TipoNotificacao Tipo, string Texto);

// Mensagens para o cliente: "Alojamento juntado à reserva", "Não foi possível contactar o MyHotels", ...
public interface INotificacoes
{
    IReadOnlyList<Notificacao> Ativas { get; }

    // Avisa o <Notificacoes /> de que a lista mudou.
    event Action? Mudou;

    void Sucesso(string texto);
    void Erro(string texto);   // fica até o cliente a fechar
    void Aviso(string texto);
    void Info(string texto);

    void Fechar(Guid id);
}