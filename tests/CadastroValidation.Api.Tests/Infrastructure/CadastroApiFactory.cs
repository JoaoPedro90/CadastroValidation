using CadastroValidation.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CadastroValidation.Api.Tests.Infrastructure;

/// <summary>
/// Sobe a API em memória usando SQLite in-memory no lugar do SQL Server
/// e com a aplicação automática de migrations desativada.
/// </summary>
public class CadastroApiFactory : WebApplicationFactory<Program>
{
    /// <summary>Ambiente de hospedagem usado pela API nos testes.</summary>
    protected virtual string Ambiente => "Testing";

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Ambiente);
        builder.UseSetting("Database:ApplyMigrationsOnStartup", "false");
        // Garante a precedência sobre appsettings.{Ambiente}.json (ex.: Development liga as migrations).
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
            new Dictionary<string, string?> { ["Database:ApplyMigrationsOnStartup"] = "false" }));

        builder.ConfigureTestServices(services =>
        {
            // Remove o registro do SQL Server (opções + configuração do provider, EF Core 9).
            var registros = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                    || d.ServiceType == typeof(IDbContextOptionsConfiguration<AppDbContext>))
                .ToList();
            foreach (var registro in registros)
            {
                services.Remove(registro);
            }

            _connection.Open();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));

            using var scope = services.BuildServiceProvider().CreateScope();
            scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
