namespace MyHotels.API.Erros;

// Os códigos de erro: fazem parte do contrato com as apps (a app decide pelo código).
public static class CodigosErro
{
    // Gerais
    public const string DadosInvalidos = "DADOS_INVALIDOS";
    public const string NaoAutenticado = "NAO_AUTENTICADO";      // 401 sem token
    public const string SemPermissao = "SEM_PERMISSAO";          // 403 sem o role pedido
    public const string NaoEncontrado = "NAO_ENCONTRADO";
    public const string MetodoNaoPermitido = "METODO_NAO_PERMITIDO";
    public const string Conflito = "CONFLITO";
    public const string FormatoNaoSuportado = "FORMATO_NAO_SUPORTADO";
    public const string PedidoInvalido = "PEDIDO_INVALIDO";
    public const string ErroInterno = "ERRO_INTERNO";

    // Categorias
    public const string CategoriaNaoEncontrada = "CATEGORIA_NAO_ENCONTRADA";
    public const string CategoriaNomeRepetido = "CATEGORIA_NOME_REPETIDO";
    public const string CategoriaComProdutos = "CATEGORIA_COM_PRODUTOS";

    // Modos de disponibilização
    public const string ModoNaoEncontrado = "MODO_DISPONIBILIZACAO_NAO_ENCONTRADO";
    public const string ModoNomeRepetido = "MODO_DISPONIBILIZACAO_NOME_REPETIDO";
    public const string ModoEmUso = "MODO_DISPONIBILIZACAO_EM_USO";

    // Alojamentos (produtos)
    public const string ProdutoNaoEncontrado = "PRODUTO_NAO_ENCONTRADO";
    public const string ProdutoNomeRepetido = "PRODUTO_NOME_REPETIDO";

    // Imagens e base de dados
    public const string ImagemInvalida = "IMAGEM_INVALIDA";
    public const string ImagemDemasiadoGrande = "IMAGEM_DEMASIADO_GRANDE";
    public const string GravacaoRecusada = "GRAVACAO_RECUSADA";

    // ---------- Ficha 8 (aula B): autenticação ----------
    public const string TokenExpirado = "TOKEN_EXPIRADO";               // 401: passou o "exp" → renovar
    public const string TokenInvalido = "TOKEN_INVALIDO";               // 401: alterado/outro emissor → entrar outra vez
    public const string CredenciaisInvalidas = "CREDENCIAIS_INVALIDAS"; // 401: não se diz se foi o email ou a palavra-passe
    public const string SessaoExpirada = "SESSAO_EXPIRADA";             // 401: refresh já não vale
    public const string ContaPendente = "CONTA_PENDENTE";               // 403: conta não aprovada/suspensa
    public const string ContaNaoEncontrada = "CONTA_NAO_ENCONTRADA";    // 404: token válido, conta apagada
    public const string EmailRepetido = "EMAIL_REPETIDO";               // 409
    public const string PasswordFraca = "PASSWORD_FRACA";               // 400

    // ---------- Ficha 8 (aula B): favoritos e "a minha reserva" ----------
    public const string AlojamentoIndisponivel = "ALOJAMENTO_INDISPONIVEL";            // 409: não visível ou sem disponibilidade
    public const string DisponibilidadeInsuficiente = "DISPONIBILIDADE_INSUFICIENTE";  // 409: mais unidades do que há
    public const string DatasInvalidas = "DATAS_INVALIDAS";                            // 400: check-in passado, check-out antes, > 30 noites

    // ---------- Ficha 8 (aula C): reservas efetivas ----------
    // 404: a reserva não existe, ou é de outro cliente (não se diz qual dos dois).
    public const string ReservaNaoEncontrada = "RESERVA_NAO_ENCONTRADA";
    // 400: "A minha reserva" está vazia: não há nada para reservar.
    public const string ReservaVazia = "RESERVA_VAZIA";
    // 400: não veio morada de faturação e a conta também não tem.
    public const string MoradaEmFalta = "MORADA_EM_FALTA";
    // 409: a reserva não está no estado certo (pagar uma já paga, cancelar uma confirmada...),
    // ou outra pessoa mudou-a no mesmo instante.
    public const string ReservaEstadoInvalido = "RESERVA_ESTADO_INVALIDO";
}