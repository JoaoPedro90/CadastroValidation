using CadastroValidation.Domain.Entities;
using CadastroValidation.Domain.Exceptions;
using CadastroValidation.Domain.ValueObjects;

namespace CadastroValidation.Domain.Tests.Entities;

public class ClienteTests
{
    private static readonly DateTime Agora = new(2026, 6, 15, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Hoje = DateOnly.FromDateTime(Agora);

    private static Cliente CriarCliente(string nome = "Maria da Silva", DateOnly? nascimento = null) =>
        Cliente.Criar(
            nome,
            Email.Criar("maria@exemplo.com"),
            Cpf.Criar("529.982.247-25"),
            Telefone.Criar("(11) 98765-4321"),
            nascimento ?? new DateOnly(1990, 1, 10),
            Cep.Criar("01310-100"),
            Agora);

    [Fact]
    public void Criar_DadosValidos_PreencheTodasAsPropriedades()
    {
        var cliente = CriarCliente(nome: "  Maria da Silva  ");

        Assert.NotEqual(Guid.Empty, cliente.Id);
        Assert.Equal("Maria da Silva", cliente.Nome);
        Assert.Equal("maria@exemplo.com", cliente.Email.Valor);
        Assert.Equal("52998224725", cliente.Cpf.Valor);
        Assert.Equal("11987654321", cliente.Telefone.Valor);
        Assert.Equal(new DateOnly(1990, 1, 10), cliente.DataNascimento);
        Assert.Equal("01310100", cliente.Cep.Valor);
        Assert.Equal(Agora, cliente.DataCadastro);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Jo")]
    [InlineData("   Jo   ")]
    public void Criar_NomeCurto_LancaDomainException(string nome)
    {
        Assert.Throws<DomainException>(() => CriarCliente(nome: nome));
    }

    [Fact]
    public void Criar_NomeAcimaDe100Caracteres_LancaDomainException()
    {
        Assert.Throws<DomainException>(() => CriarCliente(nome: new string('a', 101)));
    }

    [Fact]
    public void Criar_NascimentoHoje_LancaDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => CriarCliente(nascimento: Hoje));

        Assert.Equal("A data de nascimento deve estar no passado.", ex.Message);
    }

    [Fact]
    public void Criar_NascimentoNoFuturo_LancaDomainException()
    {
        Assert.Throws<DomainException>(() => CriarCliente(nascimento: Hoje.AddDays(1)));
    }

    [Fact]
    public void Criar_MenorDeIdade_LancaDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => CriarCliente(nascimento: Hoje.AddYears(-18).AddDays(1)));

        Assert.Equal("O cliente deve ter pelo menos 18 anos.", ex.Message);
    }

    [Fact]
    public void Criar_ExatamenteDezoitoAnos_CriaCliente()
    {
        var cliente = CriarCliente(nascimento: Hoje.AddYears(-18));

        Assert.Equal(Hoje.AddYears(-18), cliente.DataNascimento);
    }

    [Fact]
    public void Atualizar_DadosValidos_AlteraDadosEMantemCpfEId()
    {
        var cliente = CriarCliente();
        var id = cliente.Id;

        cliente.Atualizar(
            "Maria Souza",
            Email.Criar("maria.souza@exemplo.com"),
            Telefone.Criar("2134567890"),
            new DateOnly(1991, 2, 20),
            Cep.Criar("20040-020"),
            Hoje);

        Assert.Equal(id, cliente.Id);
        Assert.Equal("52998224725", cliente.Cpf.Valor);
        Assert.Equal("Maria Souza", cliente.Nome);
        Assert.Equal("maria.souza@exemplo.com", cliente.Email.Valor);
        Assert.Equal("2134567890", cliente.Telefone.Valor);
        Assert.Equal(new DateOnly(1991, 2, 20), cliente.DataNascimento);
        Assert.Equal("20040020", cliente.Cep.Valor);
    }

    [Fact]
    public void Atualizar_MenorDeIdade_LancaDomainExceptionENaoAltera()
    {
        var cliente = CriarCliente();

        Assert.Throws<DomainException>(() => cliente.Atualizar(
            "Outro Nome",
            Email.Criar("outro@exemplo.com"),
            Telefone.Criar("2134567890"),
            Hoje.AddYears(-10),
            Cep.Criar("20040-020"),
            Hoje));

        Assert.Equal("Maria da Silva", cliente.Nome);
        Assert.Equal("maria@exemplo.com", cliente.Email.Valor);
    }
}
