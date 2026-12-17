using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;
using MyHotels.RCL.API.Models;

namespace MyHotels.RCL.API.Services;

// Uma sessão guardada: os tokens e um "trinco" para as renovações.
// Sem trinco, dois pedidos que falham ao mesmo tempo renovavam com o MESMO refresh;
// o segundo era recusado (cada refresh só serve uma vez) e a sessão caía sem razão.
public class SessaoGuardada(SessaoDto tokens)
{
    public SessaoDto Tokens { get; set; } = tokens;
    public SemaphoreSlim Trinco { get; } = new(1, 1);   // só deixa passar um de cada vez
}

// O que a Web e o MAUI têm em comum: a renovação. Onde se guarda fica para as classes filhas.
public abstract class SessaoBase(IAutenticacaoApi autenticacao, ILogger logger) : ISessaoUtilizador
{
    protected IAutenticacaoApi Autenticacao { get; } = autenticacao;

    public event Action? Mudou;
    protected void AvisarMudanca() => Mudou?.Invoke();

    protected abstract Task<SessaoGuardada?> LerAsync();
    protected abstract Task GuardarAsync(SessaoGuardada sessao);
    protected abstract Task ApagarAsync();
    public abstract Task SairAsync();

    public async Task<string?> ObterTokenAsync() => (await LerAsync())?.Tokens.TokenAcesso;

    public async Task<ResultadoApi> RenovarAsync(string tokenQueFalhou)
    {
        var sessao = await LerAsync();
        if (sessao is null)
            return SessaoTerminou();

        await sessao.Trinco.WaitAsync();
        try
        {
            // Outro pedido já renovou enquanto este esperava: usa o token novo.
            if (sessao.Tokens.TokenAcesso != tokenQueFalhou)
                return ResultadoApi.Ok();

            var resultado = await Autenticacao.RenovarAsync(sessao.Tokens.RefreshToken);
            if (resultado.Sucesso)
            {
                sessao.Tokens = resultado.Dados!;
                await GuardarAsync(sessao);
                logger.LogInformation("Token renovado para {Email}; expira às {Hora:HH:mm:ss} (UTC).",
                    sessao.Tokens.Utilizador.Email, sessao.Tokens.ExpiraEm);
                return ResultadoApi.Ok();
            }

            // Sem rede: a sessão fica (o refresh pode continuar a valer).
            if (resultado.Codigo is MensagensErro.SemLigacao or MensagensErro.SemResposta)
                return resultado;

            // A API recusou o refresh (expirou, já usado, conta suspensa): acabou.
            logger.LogInformation("Renovação recusada ({Codigo}): a sessão de {Email} terminou.",
                resultado.Codigo, sessao.Tokens.Utilizador.Email);
            await ApagarAsync();
            return SessaoTerminou();
        }
        finally
        {
            sessao.Trinco.Release();
        }
    }

    private static ResultadoApi SessaoTerminou() =>
        ResultadoApi.Falha("NAO_AUTENTICADO", MensagensErro.Traduzir("NAO_AUTENTICADO"));
}