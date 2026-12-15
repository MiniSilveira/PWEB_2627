using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RCLReservas.Models;

public class LinhaReservaItem
{
    public int AlojamentoId { get; set; }
    public string NomeAlojamento { get; set; } = string.Empty;
    public decimal PrecoBase { get; set; }
    public int Noites { get; set; } = 1;
    public int Quantidade { get; set; } = 1;

    public decimal Subtotal => PrecoBase * Noites * Quantidade;
}