using CadastroValidation.Infrastructure.Persistence;

namespace CadastroValidation.Api.Extensions;

public static class MigrationExtensions
{
    /// <summary>
    /// Aplica as migrations na inicialização quando <c>Database:ApplyMigrationsOnStartup</c> for verdadeiro.
    /// Tentativas e intervalo configuráveis em <c>Database:MigrationMaxRetries</c> e
    /// <c>Database:MigrationRetryDelaySeconds</c>.
    /// </summary>
    public static async Task AplicarMigrationsSeConfiguradoAsync(this WebApplication app, CancellationToken cancellationToken)
    {
        var secao = app.Configuration.GetSection("Database");
        if (!secao.GetValue("ApplyMigrationsOnStartup", false))
        {
            return;
        }

        var maxTentativas = secao.GetValue("MigrationMaxRetries", 10);
        var intervalo = TimeSpan.FromSeconds(secao.GetValue("MigrationRetryDelaySeconds", 5));
        var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseMigrator");

        await DatabaseMigrator.AplicarMigrationsAsync(app.Services, logger, maxTentativas, intervalo, cancellationToken);
    }
}
