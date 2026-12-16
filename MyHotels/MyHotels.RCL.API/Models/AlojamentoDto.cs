using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json.Serialization;

namespace MyHotels.RCL.API.Models;

// Igual ao ProdutoDto da API (GET /api/produtos), campo a campo.
public class AlojamentoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Detalhe { get; set; }

    // Preço por noite.
    public decimal PrecoBase { get; set; }

    // Quantas unidades (quartos/apartamentos) há livres.
    public int Disponibilidade { get; set; }

    // Visível na loja (ativado na Gestão).
    public bool Visivel { get; set; }

    // Taxa de IVA (%): 6, 13 ou 23. O PrecoBase já a inclui.
    public int TaxaIva { get; set; }

    public ReferenciaDto Categoria { get; set; } = new();

    // O regime: "Só Alojamento", "Alojamento e Pequeno-Almoço", ...
    public ReferenciaDto? ModoDisponibilizacao { get; set; }

    public byte[]? Imagem { get; set; }

    // Calculada no cliente (não vem no JSON): pode ser reservado?
    [JsonIgnore]
    public bool Disponivel => Visivel && Disponibilidade > 0;
}