using System.Net;
using System.Text.Json;
using CadastroValidation.Api.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CadastroValidation.Api.Tests;

public class SwaggerTests : IClassFixture<CadastroApiDevelopmentFactory>
{
    private readonly HttpClient _client;

    public SwaggerTests(CadastroApiDevelopmentFactory factory) =>
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Fact]
    public async Task GetRaiz_EmDevelopment_RedirecionaParaSwagger()
    {
        var resposta = await _client.GetAsync("/");

        Assert.Equal(HttpStatusCode.Redirect, resposta.StatusCode);
        Assert.Equal("/swagger", resposta.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task GetSwaggerIndex_EmDevelopment_Retorna200ComHtml()
    {
        var resposta = await _client.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("text/html", resposta.Content.Headers.ContentType?.MediaType);
        Assert.Contains("CadastroValidation API", await resposta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task GetDocumentoOpenApi_EmDevelopment_ContemEndpointsDeClientesETitulo()
    {
        var resposta = await _client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        using var documento = JsonDocument.Parse(await resposta.Content.ReadAsStringAsync());
        var raiz = documento.RootElement;
        Assert.Equal("CadastroValidation API", raiz.GetProperty("info").GetProperty("title").GetString());

        var paths = raiz.GetProperty("paths");
        Assert.True(paths.TryGetProperty("/api/clientes", out var colecao));
        Assert.True(paths.TryGetProperty("/api/clientes/{id}", out _));
        Assert.False(paths.TryGetProperty("/", out _));

        var post = colecao.GetProperty("post");
        Assert.Equal("Clientes", post.GetProperty("tags")[0].GetString());
        var respostas = post.GetProperty("responses");
        Assert.True(respostas.TryGetProperty("201", out _));
        Assert.True(respostas.TryGetProperty("400", out _));
        Assert.True(respostas.TryGetProperty("409", out _));

        var exemplo = post.GetProperty("requestBody").GetProperty("content")
            .GetProperty("application/json").GetProperty("example");
        Assert.Equal("529.982.247-25", exemplo.GetProperty("cpf").GetString());
    }
}

public class SwaggerForaDeDevelopmentTests : IClassFixture<CadastroApiFactory>
{
    private readonly HttpClient _client;

    public SwaggerForaDeDevelopmentTests(CadastroApiFactory factory) =>
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Theory]
    [InlineData("/")]
    [InlineData("/swagger/index.html")]
    [InlineData("/openapi/v1.json")]
    public async Task Get_ForaDeDevelopment_Retorna404(string rota)
    {
        var resposta = await _client.GetAsync(rota);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
