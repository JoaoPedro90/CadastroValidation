using CadastroValidation.Api.Endpoints;
using CadastroValidation.Api.Extensions;
using CadastroValidation.Api.OpenApi;
using CadastroValidation.Application;
using CadastroValidation.Infrastructure;
using CadastroValidation.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddDocumentacaoOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // Documento OpenAPI (/openapi/v1.json), Swagger UI (/swagger) e redirecionamento de / para /swagger.
    app.UseDocumentacaoOpenApi();
}

app.MapHealthChecks("/health");
app.MapClientesEndpoints();

await app.AplicarMigrationsSeConfiguradoAsync(app.Lifetime.ApplicationStopping);

await app.RunAsync();

/// <summary>Exposto para os testes de integração (WebApplicationFactory).</summary>
public partial class Program;
