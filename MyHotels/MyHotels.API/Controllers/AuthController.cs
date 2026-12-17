using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHotels.API.Autenticacao;
using MyHotels.API.DTOs;
using MyHotels.API.Services;

namespace MyHotels.API.Controllers;

/// <summary>Contas e sessões: registar, entrar, renovar, sair e a minha conta.</summary>
[Route("api/auth")]
public class AuthController(IAuthService service, ChavesJwt chaves) : ApiControllerBase
{
    /// <summary>Cria uma conta de cliente (role Cliente, estado Activo).</summary>
    [HttpPost("registar")]
    [AllowAnonymous]
    public async Task<ActionResult<ContaDto>> Registar(RegistarDto dto)
    {
        var r = await service.RegistarAsync(dto);
        if (!r.Sucesso) return Erro(r);   // 400 ou 409
        return CreatedAtAction(nameof(ObterConta), null, r.Valor);   // 201
    }

    /// <summary>Entra: troca email e palavra-passe por um token de acesso e um refresh token.</summary>
    [HttpPost("entrar")]
    [AllowAnonymous]
    public async Task<ActionResult<SessaoDto>> Entrar(EntrarDto dto)
    {
        var r = await service.EntrarAsync(dto);
        if (!r.Sucesso) return Erro(r);   // 401 ou 403
        return Ok(r.Valor);
    }

    /// <summary>Renova: troca o refresh token por um par novo (o enviado deixa de valer).</summary>
    [HttpPost("renovar")]
    [AllowAnonymous]
    public async Task<ActionResult<SessaoDto>> Renovar(RefreshTokenDto dto)
    {
        var r = await service.RenovarAsync(dto.RefreshToken);
        if (!r.Sucesso) return Erro(r);   // 401 ou 403
        return Ok(r.Valor);
    }

    /// <summary>Sai: o refresh token deixa de valer.</summary>
    [HttpPost("sair")]
    [AllowAnonymous]
    public async Task<IActionResult> Sair(RefreshTokenDto dto)
    {
        await service.SairAsync(dto.RefreshToken);
        return NoContent();   // 204, sempre
    }

    /// <summary>A minha conta (o id vem do token, nunca do endereço).</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ContaDto>> ObterConta()
    {
        var r = await service.ObterContaAsync(UtilizadorId);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Altera a minha conta: nome, telemóvel, NIF e morada.</summary>
    [HttpPut("me")]
    [Authorize]
    public async Task<IActionResult> AtualizarConta(AtualizarContaDto dto)
    {
        var r = await service.AtualizarContaAsync(UtilizadorId, dto);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }

    /// <summary>A chave pública que verifica as assinaturas (para o jwt.io).</summary>
    [HttpGet("chave-publica")]
    [AllowAnonymous]
    [Produces("text/plain")]
    public ContentResult ChavePublica() => Content(chaves.PublicaPem, "text/plain");
}