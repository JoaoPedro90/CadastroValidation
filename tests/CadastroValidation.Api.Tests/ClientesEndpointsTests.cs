using System.Net;
using System.Net.Http.Json;
using CadastroValidation.Api.Tests.Infrastructure;
using CadastroValidation.Application.Clientes;
using Microsoft.AspNetCore.Mvc;

namespace CadastroValidation.Api.Tests;

public class ClientesEndpointsTests : IClassFixture<CadastroApiFactory>
{
    private const string Rota = "/api/clientes";
    private readonly HttpClient _client;

    public ClientesEndpointsTests(CadastroApiFactory factory) => _client = factory.CreateClient();

    // Cada teste usa CPF/e-mail próprios, pois o banco é compartilhado pela fixture.
    private static CriarClienteRequest NovoRequest(string cpf, string email) => new(
        Nome: "Maria da Silva",
        Email: email,
        Cpf: cpf,
        Telefone: "(11) 98765-4321",
        DataNascimento: new DateOnly(1990, 1, 10),
        Cep: "01310-100");

    private async Task<ClienteResponse> CriarAsync(CriarClienteRequest request)
    {
        var resposta = await _client.PostAsJsonAsync(Rota, request);
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        return (await resposta.Content.ReadFromJsonAsync<ClienteResponse>())!;
    }

    [Fact]
    public async Task Post_RequestValido_Retorna201ComLocationEClienteNormalizado()
    {
        var resposta = await _client.PostAsJsonAsync(Rota, NovoRequest("529.982.247-25", "Post.Valido@Exemplo.com"));

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var cliente = await resposta.Content.ReadFromJsonAsync<ClienteResponse>();
        Assert.NotNull(cliente);
        Assert.Equal("52998224725", cliente.Cpf);
        Assert.Equal("post.valido@exemplo.com", cliente.Email);
        Assert.Equal("11987654321", cliente.Telefone);
        Assert.Equal("01310100", cliente.Cep);
        Assert.EndsWith($"{Rota}/{cliente.Id}", resposta.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_RequestInvalido_Retorna400ComValidationProblemDetails()
    {
        var request = new CriarClienteRequest("Jo", "email-invalido", "111.111.111-11", "123", new DateOnly(2020, 1, 1), "123");

        var resposta = await _client.PostAsJsonAsync(Rota, request);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
        var problema = await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal(400, problema.Status);
        Assert.Equal(["O CPF informado é inválido."], problema.Errors["Cpf"]);
        Assert.Equal(["O cliente deve ter pelo menos 18 anos."], problema.Errors["DataNascimento"]);
        Assert.Contains("Nome", problema.Errors.Keys);
        Assert.Contains("Email", problema.Errors.Keys);
        Assert.Contains("Telefone", problema.Errors.Keys);
        Assert.Contains("Cep", problema.Errors.Keys);
    }

    [Fact]
    public async Task Post_CorpoVazio_Retorna400ComCamposObrigatorios()
    {
        var resposta = await _client.PostAsJsonAsync(Rota, new { });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(["O nome é obrigatório."], problema!.Errors["Nome"]);
        Assert.Equal(6, problema.Errors.Count);
    }

    [Fact]
    public async Task Post_CpfDuplicado_Retorna409()
    {
        await CriarAsync(NovoRequest("111.444.777-35", "cpf.original@exemplo.com"));

        var resposta = await _client.PostAsJsonAsync(Rota, NovoRequest("11144477735", "cpf.outro@exemplo.com"));

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(409, problema!.Status);
        Assert.Equal(["Já existe um cliente cadastrado com este CPF."], problema.Errors["Cpf"]);
    }

    [Fact]
    public async Task Post_EmailDuplicadoComCaixaDiferente_Retorna409()
    {
        await CriarAsync(NovoRequest("123.456.789-09", "duplicado@exemplo.com"));

        var resposta = await _client.PostAsJsonAsync(Rota, NovoRequest("935.411.347-80", "DUPLICADO@exemplo.com"));

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Email", problema!.Errors.Keys);
    }

    [Fact]
    public async Task GetPorId_ClienteExistente_Retorna200()
    {
        var criado = await CriarAsync(NovoRequest("853.513.468-93", "get@exemplo.com"));

        var resposta = await _client.GetAsync($"{Rota}/{criado.Id}");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var cliente = await resposta.Content.ReadFromJsonAsync<ClienteResponse>();
        Assert.Equal(criado, cliente);
    }

    [Fact]
    public async Task GetPorId_ClienteInexistente_Retorna404ProblemDetails()
    {
        var resposta = await _client.GetAsync($"{Rota}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Cliente não encontrado.", problema!.Detail);
    }

    [Fact]
    public async Task Get_ComClientes_Retorna200ComLista()
    {
        var criado = await CriarAsync(NovoRequest("714.602.380-01", "lista@exemplo.com"));

        var clientes = await _client.GetFromJsonAsync<List<ClienteResponse>>(Rota);

        Assert.NotNull(clientes);
        Assert.Contains(clientes, c => c.Id == criado.Id);
    }

    [Fact]
    public async Task Put_RequestValido_Retorna200EAtualiza()
    {
        var criado = await CriarAsync(NovoRequest("390.533.447-05", "put@exemplo.com"));
        var atualizacao = new AtualizarClienteRequest(
            "Maria Souza", "put.novo@exemplo.com", "(21) 3456-7890", new DateOnly(1991, 2, 20), "20040-020");

        var resposta = await _client.PutAsJsonAsync($"{Rota}/{criado.Id}", atualizacao);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var cliente = await _client.GetFromJsonAsync<ClienteResponse>($"{Rota}/{criado.Id}");
        Assert.Equal("Maria Souza", cliente!.Nome);
        Assert.Equal("put.novo@exemplo.com", cliente.Email);
        Assert.Equal("2134567890", cliente.Telefone);
        Assert.Equal(criado.Cpf, cliente.Cpf);
    }

    [Fact]
    public async Task Put_RequestInvalido_Retorna400()
    {
        var criado = await CriarAsync(NovoRequest("068.488.630-84", "put.invalido@exemplo.com"));
        var atualizacao = new AtualizarClienteRequest("", "x", "1", new DateOnly(2999, 1, 1), "1");

        var resposta = await _client.PutAsJsonAsync($"{Rota}/{criado.Id}", atualizacao);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(["A data de nascimento deve estar no passado."], problema!.Errors["DataNascimento"]);
    }

    [Fact]
    public async Task Put_ClienteInexistente_Retorna404()
    {
        var atualizacao = new AtualizarClienteRequest(
            "Maria Souza", "inexistente@exemplo.com", "(21) 3456-7890", new DateOnly(1991, 2, 20), "20040-020");

        var resposta = await _client.PutAsJsonAsync($"{Rota}/{Guid.NewGuid()}", atualizacao);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task Delete_ClienteExistente_Retorna204ERemove()
    {
        var criado = await CriarAsync(NovoRequest("257.812.940-15", "delete@exemplo.com"));

        var resposta = await _client.DeleteAsync($"{Rota}/{criado.Id}");

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"{Rota}/{criado.Id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_ClienteInexistente_Retorna404()
    {
        var resposta = await _client.DeleteAsync($"{Rota}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task Health_Retorna200Healthy()
    {
        var resposta = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("Healthy", await resposta.Content.ReadAsStringAsync());
    }
}
