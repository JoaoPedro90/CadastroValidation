using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CadastroValidation.Infrastructure.Persistence;

public static class DatabaseMigrator
{
    /// <summary>
    /// Aplica as migrations pendentes, tentando novamente enquanto o banco não estiver disponível
    /// (ex.: SQL Server em container ainda inicializando).
    /// </summary>
    public static async Task AplicarMigrationsAsync(
        IServiceProvider services,
        ILogger logger,
        int maxTentativas,
        TimeSpan intervalo,
        CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxTentativas, 1);

        for (var tentativa = 1; ; tentativa++)
        {
            try
            {
                await using var scope = services.CreateAsyncScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await context.Database.MigrateAsync(cancellationToken);
                logger.LogInformation("Migrations aplicadas com sucesso.");
                return;
            }
            catch (Exception ex) when (tentativa < maxTentativas && ex is not OperationCanceledException)
            {
                logger.LogWarning(
                    ex,
                    "Banco de dados indisponível (tentativa {Tentativa}/{MaxTentativas}). Nova tentativa em {Intervalo}s.",
                    tentativa,
                    maxTentativas,
                    intervalo.TotalSeconds);
                await Task.Delay(intervalo, cancellationToken);
            }
        }
    }
}
