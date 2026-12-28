namespace CadastroValidation.Api.Tests.Infrastructure;

/// <summary>Sobe a API no ambiente Development, onde OpenAPI e Swagger UI ficam habilitados.</summary>
public sealed class CadastroApiDevelopmentFactory : CadastroApiFactory
{
    protected override string Ambiente => "Development";
}
