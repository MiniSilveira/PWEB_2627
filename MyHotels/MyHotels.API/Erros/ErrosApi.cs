using Microsoft.AspNetCore.Http;

namespace MyHotels.API.Erros;

// O formato único de TODOS os erros (ProblemDetails + "codigo" + "traceId").
public static class ErrosApi
{
    // Onde o controller deixa o código específico (ApiControllerBase.Erro).
    public const string ChaveCodigo = "codigoErro";

    // Ficha 8: onde o JwtBearer deixa o "detail" (não passa por um controller).
    public const string ChaveDetalhe = "detalheErro";

    public static void Personalizar(ProblemDetailsContext contexto)
    {
        var pd = contexto.ProblemDetails;
        var status = pd.Status ?? StatusCodes.Status500InternalServerError;

        var (titulo, codigo, detalhe) = status switch
        {
            400 => ("Os dados enviados têm erros.", CodigosErro.DadosInvalidos, "Corrija os campos assinalados e tente outra vez."),
            401 => ("Não autenticado.", CodigosErro.NaoAutenticado, "É preciso iniciar sessão."),
            403 => ("Sem permissão.", CodigosErro.SemPermissao, "Não tem permissão para esta operação."),
            404 => ("Não encontrado.", CodigosErro.NaoEncontrado, "O recurso pedido não existe."),
            405 => ("Método não permitido.", CodigosErro.MetodoNaoPermitido, "Este endereço não aceita este verbo HTTP."),
            409 => ("Conflito com os dados existentes.", CodigosErro.Conflito, "A operação não pode ser concluída com o estado atual dos dados."),
            415 => ("Formato não suportado.", CodigosErro.FormatoNaoSuportado, "O corpo do pedido tem de ser JSON."),
            < 500 => ("Pedido inválido.", CodigosErro.PedidoInvalido, "O pedido não pode ser atendido."),
            _ => ("Erro interno do servidor.", CodigosErro.ErroInterno, "Ocorreu um erro inesperado.")
        };

        pd.Title = titulo;

        // Um detalhe deixado no pedido (pelo JwtBearer) substitui o texto por omissão.
        if (contexto.HttpContext.Items[ChaveDetalhe] is string detalheDoPedido)
            detalhe = detalheDoPedido;

        // Num 500 nunca se mostra o detalhe real (fica na consola).
        if (status >= 500 || string.IsNullOrWhiteSpace(pd.Detail))
            pd.Detail = detalhe;

        if (contexto.HttpContext.Items[ChaveCodigo] is string codigoDoService)
            codigo = codigoDoService;

        pd.Extensions["codigo"] = codigo;
        pd.Extensions["traceId"] = contexto.HttpContext.TraceIdentifier;
    }
}