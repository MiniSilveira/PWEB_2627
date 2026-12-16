using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHotels.RCL.API.Models;

// Referência curta: { "id": 1, "nome": "Hotéis" }. Igual à da API.
public class ReferenciaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}