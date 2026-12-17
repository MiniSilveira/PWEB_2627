using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHotels.RCL.API.Services;

// Catálogo único: código de erro → frase para o cliente. O cliente nunca vê "Error 409".
public static class MensagensErro
{
    public const string SemLigacao = "SEM_LIGACAO";
    public const string SemResposta = "SEM_RESPOSTA";
    public const string RespostaInvalida = "RESPOSTA_INVALIDA";

    private static readonly Dictionary<string, string> Frases = new()
    {
        [SemLigacao] = "Não foi possível contactar o MyHotels. Verifica a ligação à internet.",
        [SemResposta] = "O MyHotels está a demorar a responder. Tenta outra vez daqui a pouco.",
        [RespostaInvalida] = "O MyHotels respondeu de forma inesperada. Tenta outra vez.",
        // Aula B: os 401 querem todos dizer o mesmo, para o cliente.
        ["NAO_AUTENTICADO"] = "A sessão terminou. Entra outra vez.",
        ["SESSAO_EXPIRADA"] = "A sessão terminou. Entra outra vez.",
        ["TOKEN_EXPIRADO"] = "A sessão terminou. Entra outra vez.",
        ["TOKEN_INVALIDO"] = "A sessão terminou. Entra outra vez.",
        ["CONTA_PENDENTE"] = "A tua conta não está ativa. Contacta o MyHotels.",
        ["SEM_PERMISSAO"] = "Não tens permissão para fazer isto.",
        ["NAO_ENCONTRADO"] = "Não encontrámos o que procuravas.",
        ["ALOJAMENTO_NAO_ENCONTRADO"] = "Este alojamento já não existe.",
        ["PRODUTO_NAO_ENCONTRADO"] = "Este alojamento já não existe.",
        ["CATEGORIA_NAO_ENCONTRADA"] = "Esta categoria já não existe.",
        ["ERRO_INTERNO"] = "Aconteceu um erro no servidor. Tenta outra vez daqui a pouco."
    };

    private const string Generica = "Não foi possível concluir o pedido. Tenta outra vez.";

    public static string Traduzir(string codigo, string? detalheDaApi = null)
    {
        if (Frases.TryGetValue(codigo, out var frase))
            return frase;
        return string.IsNullOrWhiteSpace(detalheDaApi) ? Generica : detalheDaApi;
    }
}