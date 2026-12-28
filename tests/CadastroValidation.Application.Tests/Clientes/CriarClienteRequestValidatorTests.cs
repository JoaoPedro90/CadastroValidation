using CadastroValidation.Application.Clientes;
using CadastroValidation.Application.Clientes.Validators;
using CadastroValidation.Application.Tests.Fakes;
using FluentValidation.TestHelper;

namespace CadastroValidation.Application.Tests.Clientes;

public class CriarClienteRequestValidatorTests
{
    private static readonly DateOnly Hoje = DateOnly.FromDateTime(FixedTimeProvider.Padrao.UtcDateTime);

    private readonly CriarClienteRequestValidator _validator = new(new FixedTimeProvider());

    internal static CriarClienteRequest RequestValido() => new(
        Nome: "Maria da Silva",
        Email: "maria@exemplo.com",
        Cpf: "529.982.247-25",
        Telefone: "(11) 98765-4321",
        DataNascimento: new DateOnly(1990, 1, 10),
        Cep: "01310-100");

    [Fact]
    public void Validate_RequestValido_NaoRetornaErros()
    {
        var resultado = _validator.TestValidate(RequestValido());

        resultado.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_RequestVazio_RetornaErroDeObrigatoriedadeEmTodosOsCampos()
    {
        var resultado = _validator.TestValidate(new CriarClienteRequest(null, null, null, null, null, null));

        resultado.ShouldHaveValidationErrorFor(x => x.Nome).WithErrorMessage("O nome é obrigatório.");
        resultado.ShouldHaveValidationErrorFor(x => x.Email).WithErrorMessage("O e-mail é obrigatório.");
        resultado.ShouldHaveValidationErrorFor(x => x.Cpf).WithErrorMessage("O CPF é obrigatório.");
        resultado.ShouldHaveValidationErrorFor(x => x.Telefone).WithErrorMessage("O telefone é obrigatório.");
        resultado.ShouldHaveValidationErrorFor(x => x.DataNascimento).WithErrorMessage("A data de nascimento é obrigatória.");
        resultado.ShouldHaveValidationErrorFor(x => x.Cep).WithErrorMessage("O CEP é obrigatório.");
        Assert.Equal(6, resultado.Errors.Count);
    }

    [Theory]
    [InlineData("Jo")]
    [InlineData("  Jo  ")]
    public void Validate_NomeComMenosDe3Caracteres_RetornaErro(string nome)
    {
        var resultado = _validator.TestValidate(RequestValido() with { Nome = nome });

        resultado.ShouldHaveValidationErrorFor(x => x.Nome)
            .WithErrorMessage("O nome deve ter entre 3 e 100 caracteres.");
    }

    [Fact]
    public void Validate_NomeComMaisDe100Caracteres_RetornaErro()
    {
        var resultado = _validator.TestValidate(RequestValido() with { Nome = new string('a', 101) });

        resultado.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Theory]
    [InlineData("Ana")]
    [InlineData("José de Oliveira")]
    public void Validate_NomeNoLimite_NaoRetornaErro(string nome)
    {
        var resultado = _validator.TestValidate(RequestValido() with { Nome = nome });

        resultado.ShouldNotHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Validate_NomeCom100Caracteres_NaoRetornaErro()
    {
        var resultado = _validator.TestValidate(RequestValido() with { Nome = new string('a', 100) });

        resultado.ShouldNotHaveValidationErrorFor(x => x.Nome);
    }

    [Theory]
    [InlineData("maria")]
    [InlineData("maria@")]
    [InlineData("maria@exemplo")]
    [InlineData("maria exemplo@x.com")]
    public void Validate_EmailInvalido_RetornaErro(string email)
    {
        var resultado = _validator.TestValidate(RequestValido() with { Email = email });

        resultado.ShouldHaveValidationErrorFor(x => x.Email).WithErrorMessage("O e-mail informado é inválido.");
    }

    [Theory]
    [InlineData("52998224724")]
    [InlineData("529.982.247-35")]
    [InlineData("111.111.111-11")]
    [InlineData("00000000000")]
    [InlineData("1234")]
    [InlineData("abc.def.ghi-jk")]
    public void Validate_CpfInvalido_RetornaErro(string cpf)
    {
        var resultado = _validator.TestValidate(RequestValido() with { Cpf = cpf });

        resultado.ShouldHaveValidationErrorFor(x => x.Cpf).WithErrorMessage("O CPF informado é inválido.");
    }

    [Theory]
    [InlineData("52998224725")]
    [InlineData("529.982.247-25")]
    [InlineData("111.444.777-35")]
    public void Validate_CpfValidoComOuSemMascara_NaoRetornaErro(string cpf)
    {
        var resultado = _validator.TestValidate(RequestValido() with { Cpf = cpf });

        resultado.ShouldNotHaveValidationErrorFor(x => x.Cpf);
    }

    [Theory]
    [InlineData("123456789")]
    [InlineData("119876543210")]
    [InlineData("(11) 8765-43210")]
    [InlineData("telefone")]
    public void Validate_TelefoneInvalido_RetornaErro(string telefone)
    {
        var resultado = _validator.TestValidate(RequestValido() with { Telefone = telefone });

        resultado.ShouldHaveValidationErrorFor(x => x.Telefone);
    }

    [Theory]
    [InlineData("(21) 3456-7890")]
    [InlineData("11987654321")]
    public void Validate_TelefoneValido_NaoRetornaErro(string telefone)
    {
        var resultado = _validator.TestValidate(RequestValido() with { Telefone = telefone });

        resultado.ShouldNotHaveValidationErrorFor(x => x.Telefone);
    }

    [Theory]
    [InlineData("0131010")]
    [InlineData("013101000")]
    [InlineData("01310-1OO")]
    public void Validate_CepInvalido_RetornaErro(string cep)
    {
        var resultado = _validator.TestValidate(RequestValido() with { Cep = cep });

        resultado.ShouldHaveValidationErrorFor(x => x.Cep).WithErrorMessage("O CEP informado é inválido. Informe 8 dígitos.");
    }

    [Fact]
    public void Validate_DataNascimentoNoFuturo_RetornaErro()
    {
        var resultado = _validator.TestValidate(RequestValido() with { DataNascimento = Hoje.AddDays(1) });

        resultado.ShouldHaveValidationErrorFor(x => x.DataNascimento)
            .WithErrorMessage("A data de nascimento deve estar no passado.")
            .Only();
    }

    [Fact]
    public void Validate_DataNascimentoHoje_RetornaErro()
    {
        var resultado = _validator.TestValidate(RequestValido() with { DataNascimento = Hoje });

        resultado.ShouldHaveValidationErrorFor(x => x.DataNascimento)
            .WithErrorMessage("A data de nascimento deve estar no passado.");
    }

    [Fact]
    public void Validate_MenorDe18Anos_RetornaErro()
    {
        var resultado = _validator.TestValidate(RequestValido() with { DataNascimento = Hoje.AddYears(-18).AddDays(1) });

        resultado.ShouldHaveValidationErrorFor(x => x.DataNascimento)
            .WithErrorMessage("O cliente deve ter pelo menos 18 anos.");
    }

    [Fact]
    public void Validate_Exatamente18Anos_NaoRetornaErro()
    {
        var resultado = _validator.TestValidate(RequestValido() with { DataNascimento = Hoje.AddYears(-18) });

        resultado.ShouldNotHaveValidationErrorFor(x => x.DataNascimento);
    }
}
