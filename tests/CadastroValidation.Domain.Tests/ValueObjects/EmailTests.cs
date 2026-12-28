using CadastroValidation.Domain.Exceptions;
using CadastroValidation.Domain.ValueObjects;

namespace CadastroValidation.Domain.Tests.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("joao@exemplo.com", "joao@exemplo.com")]
    [InlineData("  Joao.Silva@Exemplo.COM.br ", "joao.silva@exemplo.com.br")]
    [InlineData("maria+cadastro@sub.dominio.io", "maria+cadastro@sub.dominio.io")]
    public void Criar_EmailValido_NormalizaParaMinusculasSemEspacos(string entrada, string esperado)
    {
        Assert.Equal(esperado, Email.Criar(entrada).Valor);
    }

    [Theory]
    [InlineData("joao")]
    [InlineData("joao@")]
    [InlineData("@exemplo.com")]
    [InlineData("joao@exemplo")]
    [InlineData("joao@exemplo.c")]
    [InlineData("jo ao@exemplo.com")]
    [InlineData("joao@@exemplo.com")]
    [InlineData("joao@-exemplo.com")]
    [InlineData("")]
    [InlineData(null)]
    public void Criar_EmailInvalido_LancaDomainException(string? entrada)
    {
        Assert.Throws<DomainException>(() => Email.Criar(entrada));
    }

    [Fact]
    public void Criar_EmailAcimaDoTamanhoMaximo_LancaDomainException()
    {
        var email = new string('a', 250) + "@x.com";

        Assert.Throws<DomainException>(() => Email.Criar(email));
    }
}
