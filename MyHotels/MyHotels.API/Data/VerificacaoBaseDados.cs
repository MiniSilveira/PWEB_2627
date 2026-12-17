using Microsoft.EntityFrameworkCore;

namespace MyHotels.API.Data;

// No arranque: a base de dados existe e tem as tabelas que a API usa?
// A API não tem migrations (o esquema é da Gestão), por isso pergunta-se às próprias tabelas:
// se uma faltar, o SQL Server dá erro e a API para com uma mensagem clara.
public static class VerificacaoBaseDados
{
    public static async Task ExecutarAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        if (!await context.Database.CanConnectAsync())
        {
            logger.LogCritical("A API não arrancou: não foi possível ligar à base de dados.");
            throw new InvalidOperationException("Sem ligação à base de dados.");
        }

        try
        {
            // Um pedido mínimo a cada tabela das aulas B e C (e às colunas novas da C).
            await context.Favoritos.AnyAsync();
            await context.ReservaItens.AnyAsync();
            await context.Reservas.Select(r => r.ReferenciaDocumentos).AnyAsync();
            await context.LinhasReserva.Select(l => l.QuantidadeConfirmada).AnyAsync();
            await context.AcoesReserva.AnyAsync();
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "A API não arrancou: falta uma tabela ou coluna. " +
                "Corre Update-Database no projeto MyHotels.Gestao (migration ReservasAulaC).");
            throw;
        }
    }
}