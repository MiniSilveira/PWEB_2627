namespace MyHotels.Gestao.Entities;

// As taxas de IVA (%), num só sítio. Validação, CHECK da BD e caixa de escolha leem daqui.
// Os preços já incluem IVA; a taxa serve para o resumo fiscal da reserva (aula C).
public static class TaxasIva
{
    public const int Reduzida = 6;      // alojamento turístico
    public const int Intermedia = 13;
    public const int Normal = 23;

    public static readonly int[] Todas = [Reduzida, Intermedia, Normal];

    public static string Nome(int taxa) => taxa switch
    {
        Reduzida => "Reduzida",
        Intermedia => "Intermédia",
        Normal => "Normal",
        _ => "Desconhecida"
    };
}