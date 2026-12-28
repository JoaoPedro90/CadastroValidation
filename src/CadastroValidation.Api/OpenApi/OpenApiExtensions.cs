using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;

namespace CadastroValidation.Api.OpenApi;

public static class OpenApiExtensions
{
    public const string TituloDocumento = "CadastroValidation API";
    public const string RotaDocumento = "/openapi/v1.json";
    public const string RotaSwagger = "swagger";

    /// <summary>
    /// Registra o documento OpenAPI (Microsoft.AspNetCore.OpenApi) com título, descrição
    /// e exemplos de request para os endpoints de cadastro.
    /// </summary>
    public static IServiceCollection AddDocumentacaoOpenApi(this IServiceCollection services) =>
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = TituloDocumento,
                    Version = "v1",
                    Description = "API de cadastro de clientes com validação de CPF, e-mail, telefone, CEP e idade mínima. "
                        + "Erros de validação são retornados como ValidationProblemDetails (RFC 9457).",
                };
                return Task.CompletedTask;
            });

            options.AddOperationTransformer((operation, context, _) =>
            {
                var nomeEndpoint = context.Description.ActionDescriptor.EndpointMetadata
                    .OfType<IEndpointNameMetadata>()
                    .FirstOrDefault()?.EndpointName;

                var exemplo = nomeEndpoint switch
                {
                    "CriarCliente" => ExemploCriarCliente(),
                    "AtualizarCliente" => ExemploAtualizarCliente(),
                    _ => null,
                };

                if (exemplo is not null
                    && operation.RequestBody?.Content.TryGetValue("application/json", out var conteudo) == true)
                {
                    conteudo.Example = exemplo;
                }

                return Task.CompletedTask;
            });
        });

    /// <summary>
    /// Expõe o documento OpenAPI, a Swagger UI em <c>/swagger</c> e redireciona <c>/</c> para ela.
    /// </summary>
    public static WebApplication UseDocumentacaoOpenApi(this WebApplication app)
    {
        app.MapOpenApi();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint(RotaDocumento, TituloDocumento);
            options.RoutePrefix = RotaSwagger;
            options.DocumentTitle = TituloDocumento;
        });

        app.MapGet("/", () => Results.Redirect($"/{RotaSwagger}"))
            .ExcludeFromDescription();

        return app;
    }

    private static OpenApiObject ExemploCriarCliente() => new()
    {
        ["nome"] = new OpenApiString("Maria da Silva"),
        ["email"] = new OpenApiString("maria.silva@exemplo.com"),
        ["cpf"] = new OpenApiString("529.982.247-25"),
        ["telefone"] = new OpenApiString("(11) 98765-4321"),
        ["dataNascimento"] = new OpenApiString("1990-01-10"),
        ["cep"] = new OpenApiString("01310-100"),
    };

    private static OpenApiObject ExemploAtualizarCliente() => new()
    {
        ["nome"] = new OpenApiString("Maria Souza"),
        ["email"] = new OpenApiString("maria.souza@exemplo.com"),
        ["telefone"] = new OpenApiString("(21) 3456-7890"),
        ["dataNascimento"] = new OpenApiString("1990-01-10"),
        ["cep"] = new OpenApiString("20040-020"),
    };
}
