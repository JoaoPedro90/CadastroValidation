using CadastroValidation.Application.Clientes;
using CadastroValidation.Application.Clientes.Validators;
using CadastroValidation.Application.Tests.Fakes;
using FluentValidation.TestHelper;

namespace CadastroValidation.Application.Tests.Clientes;

public class AtualizarClienteRequestValidatorTests
{
    private readonly AtualizarClienteRequestValidator _validator = new(new FixedTimeProvider());

    internal static AtualizarClienteRequest RequestValido() => new(
        Nome: "Maria Souza",
        Email: "maria.souza@exemplo.com",
        Telefone: "(21) 3456-7890",
        DataNascimento: new DateOnly(1991, 2, 20),
        Cep: "20040-020");

    [Fact]
    public void Validate_RequestValido_NaoRetornaErros()
    {
        _validator.TestValidate(RequestValido()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_RequestVazio_RetornaErroEmTodosOsCampos()
    {
        var resultado = _validator.TestValidate(new AtualizarClienteRequest(null, null, null, null, null));

        resultado.ShouldHaveValidationErrorFor(x => x.Nome);
        resultado.ShouldHaveValidationErrorFor(x => x.Email);
        resultado.ShouldHaveValidationErrorFor(x => x.Telefone);
        resultado.ShouldHaveValidationErrorFor(x => x.DataNascimento);
        resultado.ShouldHaveValidationErrorFor(x => x.Cep);
    }

    [Fact]
    public void Validate_MenorDe18Anos_RetornaErro()
    {
        var resultado = _validator.TestValidate(RequestValido() with { DataNascimento = new DateOnly(2010, 1, 1) });

        resultado.ShouldHaveValidationErrorFor(x => x.DataNascimento)
            .WithErrorMessage("O cliente deve ter pelo menos 18 anos.");
    }

    [Fact]
    public void Validate_EmailInvalido_RetornaErro()
    {
        var resultado = _validator.TestValidate(RequestValido() with { Email = "invalido@" });

        resultado.ShouldHaveValidationErrorFor(x => x.Email);
    }
}
