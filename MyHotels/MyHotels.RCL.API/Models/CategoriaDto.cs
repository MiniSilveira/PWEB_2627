using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHotels.RCL.API.Models;

// Igual ao CategoriaDto da API (GET /api/categorias).
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public byte[]? Imagem { get; set; }
}