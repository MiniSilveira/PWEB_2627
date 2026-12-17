using Microsoft.AspNetCore.Mvc;
using MyHotels.API.Autenticacao;
using MyHotels.API.Erros;
using MyHotels.API.Services;

namespace MyHotels.API.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    // Ficha 8: o id de quem fez o pedido, lido do token (claim "sub").
    // O utilizador vem SEMPRE daqui, nunca do endereço (senão bastava mudar o id no URL).
    protected string UtilizadorId => User.FindFirst(NomesClaims.Id)?.Value ?? "";

    // Traduz o Resultado do Service no status code HTTP.
    protected ActionResult Erro<T>(Resultado<T> resultado)
    {
        HttpContext.Items[ErrosApi.ChaveCodigo] = resultado.Codigo;

        var status = resultado.StatusErro switch
        {
            400 or 401 or 403 or 404 or 409 => resultado.StatusErro,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(detail: resultado.Mensagem, statusCode: status);
    }
}