namespace MyHotels.Gestao.Entities;

// Os estados de uma reserva (regra de negócio do MyHotels):
//
//   AguardaPagamento → Paga → Confirmada → Concluida
//          ↓            ↓
//      Cancelada    Rejeitada (devolve a disponibilidade)
public static class EstadoReserva
{
    public const string AguardaPagamento = "AguardaPagamento";
    public const string Paga = "Paga";
    public const string Confirmada = "Confirmada";
    public const string Concluida = "Concluida";
    public const string Rejeitada = "Rejeitada";
    public const string Cancelada = "Cancelada";
}