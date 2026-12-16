namespace MyHotels.RCL.Comum.Services;

// Registado como Scoped nas duas apps: na Web, um por separador; no MAUI, um para a app.
public class ServicoNotificacoes : INotificacoes
{
    private static readonly TimeSpan Duracao = TimeSpan.FromSeconds(4);
    private readonly List<Notificacao> ativas = [];

    public IReadOnlyList<Notificacao> Ativas => ativas;
    public event Action? Mudou;

    public void Sucesso(string texto) => Mostrar(TipoNotificacao.Sucesso, texto, fechaSozinha: true);
    public void Erro(string texto) => Mostrar(TipoNotificacao.Erro, texto, fechaSozinha: false);
    public void Aviso(string texto) => Mostrar(TipoNotificacao.Aviso, texto, fechaSozinha: true);
    public void Info(string texto) => Mostrar(TipoNotificacao.Info, texto, fechaSozinha: true);

    public void Fechar(Guid id)
    {
        if (ativas.RemoveAll(n => n.Id == id) > 0)
            Mudou?.Invoke();
    }

    private void Mostrar(TipoNotificacao tipo, string texto, bool fechaSozinha)
    {
        var notificacao = new Notificacao(Guid.NewGuid(), tipo, texto);
        ativas.Add(notificacao);
        Mudou?.Invoke();

        // Arranca a contagem sem esperar por ela.
        if (fechaSozinha)
            _ = FecharDepoisAsync(notificacao.Id);
    }

    private async Task FecharDepoisAsync(Guid id)
    {
        await Task.Delay(Duracao);
        Fechar(id);
    }
}