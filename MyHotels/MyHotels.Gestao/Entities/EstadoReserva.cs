namespace MyHotels.Gestao.Entities;

// Os estados de uma reserva e as regras de passagem (aula C).
//
//   AguardaPagamento → Paga → Confirmada → DocumentosEnviados → Concluida
//     (o cliente paga)  (funcionário confirma) (envia documentos)  (fim da estadia)
//                        ↘ Rejeitada (funcionário, com motivo)
//
//   Cancelada: o cliente cancela até Paga; um funcionário, até Confirmada.
//   Rejeitar e cancelar devolvem as unidades à disponibilidade.
//
// Este ficheiro é copiado para a API (só muda o namespace): as regras são as mesmas nos dois lados.
public static class EstadoReserva
{
    public const string AguardaPagamento = "AguardaPagamento";
    public const string Paga = "Paga";
    public const string Confirmada = "Confirmada";
    // Aula C: os documentos da reserva foram enviados ao cliente (envio simulado).
    public const string DocumentosEnviados = "DocumentosEnviados";
    public const string Concluida = "Concluida";
    public const string Rejeitada = "Rejeitada";
    public const string Cancelada = "Cancelada";

    // Todos, pela ordem do percurso (para as caixas de filtro).
    public static readonly string[] Todos =
        [AguardaPagamento, Paga, Confirmada, DocumentosEnviados, Concluida, Rejeitada, Cancelada];

    // O nome para mostrar.
    public static string Nome(string estado) => estado switch
    {
        AguardaPagamento => "A aguardar pagamento",
        Paga => "Paga, a aguardar confirmação",
        Confirmada => "Confirmada",
        DocumentosEnviados => "Documentos enviados",
        Concluida => "Concluída",
        Rejeitada => "Rejeitada",
        Cancelada => "Cancelada",
        _ => estado
    };

    // O cliente pode cancelar enquanto a loja não confirmar.
    public static bool ClientePodeCancelar(string estado) => estado is AguardaPagamento or Paga;

    // Um funcionário pode cancelar até enviar os documentos.
    public static bool FuncionarioPodeCancelar(string estado) => estado is AguardaPagamento or Paga or Confirmada;

    // Só se rejeita uma reserva paga que ainda não foi confirmada.
    public static bool PodeRejeitar(string estado) => estado is Paga;

    // O cliente já pagou? (ao cancelar ou rejeitar, o histórico regista um reembolso simulado).
    public static bool JaPaga(string estado) => estado is Paga or Confirmada or DocumentosEnviados;

    // O passo seguinte que um funcionário pode dar, com o texto do botão. null: não há.
    // Não há passo a partir de AguardaPagamento: primeiro o cliente paga.
    public static (string Novo, string Botao)? Seguinte(string estado) => estado switch
    {
        Paga => (Confirmada, "Confirmar reserva"),
        Confirmada => (DocumentosEnviados, "Enviar documentos"),
        DocumentosEnviados => (Concluida, "Marcar como concluída"),
        _ => null
    };
}