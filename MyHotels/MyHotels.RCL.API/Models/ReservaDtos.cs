using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHotels.RCL.API.Models;

public class LinhaReservaDto
{
    public int Id { get; set; }
    public int AlojamentoId { get; set; }
    public string AlojamentoNome { get; set; } = string.Empty;
    public string? ImagemUrl { get; set; }
    public DateTime DataCheckIn { get; set; }
    public DateTime DataCheckOut { get; set; }
    public int NumeroHospedes { get; set; } = 1;
    public decimal PrecoPorNoite { get; set; }

    public int NumeroNoites => Math.Max(1, (DataCheckOut.Date - DataCheckIn.Date).Days);
    public decimal Subtotal => PrecoPorNoite * NumeroNoites;
}

public class ReservaDto
{
    public int Id { get; set; }
    public DateTime DataReserva { get; set; }
    public string Estado { get; set; } = "Pendente";
    public decimal Total { get; set; }
    public List<LinhaReservaDto> Linhas { get; set; } = [];
}

public class CriarReservaRequestDto
{
    public List<CriarLinhaReservaDto> Linhas { get; set; } = [];
}

public class CriarLinhaReservaDto
{
    public int AlojamentoId { get; set; }
    public DateTime DataCheckIn { get; set; }
    public DateTime DataCheckOut { get; set; }
    public int NumeroHospedes { get; set; } = 1;
}
