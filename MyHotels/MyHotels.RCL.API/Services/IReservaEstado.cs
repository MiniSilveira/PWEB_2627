using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Uma linha como se guarda: o alojamento, as datas e quantas unidades (quartos/apartamentos).
public record LinhaReserva(int AlojamentoId, DateOnly CheckIn, DateOnly CheckOut, int Quantidade);

// Uma linha pronta a mostrar, com os dados atuais da API.
public record ItemReserva(AlojamentoDto Alojamento, DateOnly CheckIn, DateOnly CheckOut, int Quantidade)
{
    public int Noites => CheckOut.DayNumber - CheckIn.DayNumber;
    public decimal Subtotal => Alojamento.PrecoBase * Noites * Quantidade;
}

// A reserva completa para a página: as linhas e os avisos ("Só há 2 unidades...").
public record ReservaDetalhe(List<ItemReserva> Itens, List<string> Avisos)
{
    public decimal Total => Itens.Sum(i => i.Subtotal);
}

// "A minha reserva", partilhada por toda a app (botões, contador do topo, página /reserva).
// Hoje no dispositivo; na aula B, na conta.
public interface IReservaEstado
{
    event Action? Mudou;

    // Quantos alojamentos diferentes (contador do topo).
    int Total { get; }

    // Quanto custa, com os preços atuais; null enquanto não se sabem os preços.
    decimal? Valor { get; }

    Task CarregarAsync();

    // A linha deste alojamento, ou null se não estiver na reserva.
    LinhaReserva? LinhaDe(int alojamentoId);

    // Máximo de unidades: a disponibilidade; 0 se não estiver disponível.
    static int Maximo(AlojamentoDto alojamento) => alojamento.Disponivel ? alojamento.Disponibilidade : 0;

    // Põe (ou muda) o alojamento na reserva. Recusa datas e quantidades inválidas, com mensagem clara.
    Task<ResultadoApi> DefinirAsync(AlojamentoDto alojamento, DateOnly checkIn, DateOnly checkOut, int quantidade);

    Task RemoverAsync(int alojamentoId);
    Task LimparAsync();

    // As linhas com os dados atuais. Corrige o que deixou de ser possível e explica (Avisos).
    Task<ResultadoApi<ReservaDetalhe>> ObterDetalheAsync();

    List<string> RetirarAvisos() => [];
}