using CadastroValidation.Application.Abstractions;
using CadastroValidation.Application.Clientes;
using CadastroValidation.Application.Clientes.Validators;
using CadastroValidation.Application.Common;
using CadastroValidation.Application.Tests.Fakes;
using CadastroValidation.Domain.Entities;
using CadastroValidation.Domain.ValueObjects;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace CadastroValidation.Application.Tests.Clientes;

public class ClienteServiceTests
{
    private readonly IClienteRepository _repository = Substitute.For<IClienteRepository>();
    private readonly FixedTimeProvider _timeProvider = new();
    private readonly ClienteService _service;

    public ClienteServiceTests()
    {
        _service = new ClienteService(
            _repository,
            new CriarClienteRequestValidator(_timeProvider),
            new AtualizarClienteRequestValidator(_timeProvider),
            _timeProvider);
    }

    private Cliente ClienteExistente() => Cliente.Criar(
        "Maria da Silva",
        Email.Criar("maria@exemplo.com"),
        Cpf.Criar("52998224725"),
        Telefone.Criar("11987654321"),
        new DateOnly(1990, 1, 10),
        Cep.Criar("01310100"),
        _timeProvider.GetUtcNow().UtcDateTime);

    [Fact]
    public async Task CriarAsync_RequestValido_PersisteERetornaClienteNormalizado()
    {
        var resultado = await _service.CriarAsync(CriarClienteRequestValidatorTests.RequestValido(), CancellationToken.None);

        Assert.True(resultado.Sucesso);
        var cliente = resultado.Valor!;
        Assert.Equal("52998224725", cliente.Cpf);
        Assert.Equal("11987654321", cliente.Telefone);
        Assert.Equal("01310100", cliente.Cep);
        Assert.Equal(FixedTimeProvider.Padrao.UtcDateTime, cliente.DataCadastro);
        await _repository.Received(1).AdicionarAsync(Arg.Is<Cliente>(c => c.Id == cliente.Id), Arg.Any<CancellationToken>());
        await _repository.Received(1).SalvarAlteracoesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CriarAsync_RequestInvalido_RetornaErroDeValidacaoSemPersistir()
    {
        var request = CriarClienteRequestValidatorTests.RequestValido() with { Cpf = "11111111111", Cep = "1" };

        var resultado = await _service.CriarAsync(request, CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal(TipoErro.Validacao, resultado.Erro!.Tipo);
        Assert.Contains("Cpf", resultado.Erro.Erros.Keys);
        Assert.Contains("Cep", resultado.Erro.Erros.Keys);
        await _repository.DidNotReceiveWithAnyArgs().AdicionarAsync(default!, default);
    }

    [Fact]
    public async Task CriarAsync_CpfDuplicado_RetornaConflito()
    {
        _repository.ExisteCpfAsync(Arg.Any<Cpf>(), Arg.Any<CancellationToken>()).Returns(true);

        var resultado = await _service.CriarAsync(CriarClienteRequestValidatorTests.RequestValido(), CancellationToken.None);

        Assert.Equal(TipoErro.Conflito, resultado.Erro!.Tipo);
        Assert.Equal([ClienteService.MensagemCpfDuplicado], resultado.Erro.Erros["Cpf"]);
        await _repository.DidNotReceiveWithAnyArgs().AdicionarAsync(default!, default);
    }

    [Fact]
    public async Task CriarAsync_EmailDuplicado_RetornaConflito()
    {
        _repository.ExisteEmailAsync(Arg.Any<Email>(), null, Arg.Any<CancellationToken>()).Returns(true);

        var resultado = await _service.CriarAsync(CriarClienteRequestValidatorTests.RequestValido(), CancellationToken.None);

        Assert.Equal(TipoErro.Conflito, resultado.Erro!.Tipo);
        Assert.Equal([ClienteService.MensagemEmailDuplicado], resultado.Erro.Erros["Email"]);
    }

    [Fact]
    public async Task CriarAsync_ViolacaoDeIndiceUnicoAoSalvar_RetornaConflito()
    {
        _repository.SalvarAlteracoesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new RegistroDuplicadoException("duplicado"));

        var resultado = await _service.CriarAsync(CriarClienteRequestValidatorTests.RequestValido(), CancellationToken.None);

        Assert.Equal(TipoErro.Conflito, resultado.Erro!.Tipo);
    }

    [Fact]
    public async Task ObterPorIdAsync_ClienteExistente_RetornaCliente()
    {
        var cliente = ClienteExistente();
        _repository.ObterPorIdAsync(cliente.Id, Arg.Any<CancellationToken>()).Returns(cliente);

        var resultado = await _service.ObterPorIdAsync(cliente.Id, CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.Equal(cliente.Id, resultado.Valor!.Id);
    }

    [Fact]
    public async Task ObterPorIdAsync_ClienteInexistente_RetornaNaoEncontrado()
    {
        var resultado = await _service.ObterPorIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(TipoErro.NaoEncontrado, resultado.Erro!.Tipo);
    }

    [Fact]
    public async Task ListarAsync_ComClientes_RetornaTodos()
    {
        _repository.ListarAsync(Arg.Any<CancellationToken>()).Returns([ClienteExistente()]);

        var clientes = await _service.ListarAsync(CancellationToken.None);

        Assert.Single(clientes);
    }

    [Fact]
    public async Task AtualizarAsync_RequestValido_AtualizaESalva()
    {
        var cliente = ClienteExistente();
        _repository.ObterPorIdAsync(cliente.Id, Arg.Any<CancellationToken>()).Returns(cliente);

        var resultado = await _service.AtualizarAsync(
            cliente.Id,
            AtualizarClienteRequestValidatorTests.RequestValido(),
            CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.Equal("Maria Souza", resultado.Valor!.Nome);
        Assert.Equal("maria.souza@exemplo.com", resultado.Valor.Email);
        Assert.Equal("52998224725", resultado.Valor.Cpf);
        await _repository.Received(1).SalvarAlteracoesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AtualizarAsync_ClienteInexistente_RetornaNaoEncontrado()
    {
        var resultado = await _service.AtualizarAsync(
            Guid.NewGuid(),
            AtualizarClienteRequestValidatorTests.RequestValido(),
            CancellationToken.None);

        Assert.Equal(TipoErro.NaoEncontrado, resultado.Erro!.Tipo);
    }

    [Fact]
    public async Task AtualizarAsync_EmailDeOutroCliente_RetornaConflito()
    {
        var cliente = ClienteExistente();
        _repository.ObterPorIdAsync(cliente.Id, Arg.Any<CancellationToken>()).Returns(cliente);
        _repository.ExisteEmailAsync(Arg.Any<Email>(), cliente.Id, Arg.Any<CancellationToken>()).Returns(true);

        var resultado = await _service.AtualizarAsync(
            cliente.Id,
            AtualizarClienteRequestValidatorTests.RequestValido(),
            CancellationToken.None);

        Assert.Equal(TipoErro.Conflito, resultado.Erro!.Tipo);
        await _repository.DidNotReceiveWithAnyArgs().SalvarAlteracoesAsync(default);
    }

    [Fact]
    public async Task AtualizarAsync_RequestInvalido_RetornaErroDeValidacao()
    {
        var resultado = await _service.AtualizarAsync(
            Guid.NewGuid(),
            AtualizarClienteRequestValidatorTests.RequestValido() with { Nome = "" },
            CancellationToken.None);

        Assert.Equal(TipoErro.Validacao, resultado.Erro!.Tipo);
        Assert.Equal(["O nome é obrigatório."], resultado.Erro.Erros["Nome"]);
    }

    [Fact]
    public async Task RemoverAsync_ClienteExistente_RemoveESalva()
    {
        var cliente = ClienteExistente();
        _repository.ObterPorIdAsync(cliente.Id, Arg.Any<CancellationToken>()).Returns(cliente);

        var resultado = await _service.RemoverAsync(cliente.Id, CancellationToken.None);

        Assert.True(resultado.Sucesso);
        _repository.Received(1).Remover(cliente);
        await _repository.Received(1).SalvarAlteracoesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoverAsync_ClienteInexistente_RetornaNaoEncontrado()
    {
        var resultado = await _service.RemoverAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(TipoErro.NaoEncontrado, resultado.Erro!.Tipo);
        _repository.DidNotReceiveWithAnyArgs().Remover(default!);
    }
}
