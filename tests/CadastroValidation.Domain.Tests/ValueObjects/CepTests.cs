using CadastroValidation.Domain.Exceptions;
using CadastroValidation.Domain.ValueObjects;

namespace CadastroValidation.Domain.Tests.ValueObjects;

public class CepTests
{
    [Theory]
    [InlineData("01310-100", "01310100")]
    [InlineData("01310100", "01310100")]
    [InlineData("01.310-100", "01310100")]
    public void Criar_CepValido_NormalizaParaSomenteDigitos(string entrada, string esperado)
    {
        Assert.Equal(esperado, Cep.Criar(entrada).Valor);
    }

    [Theory]
    [InlineData("0131010")]
    [InlineData("013101000")]
    [InlineData("01310-10a")]
    [InlineData("")]
    [InlineData(null)]
    public void Criar_CepInvalido_LancaDomainException(string? entrada)
    {
        Assert.Throws<DomainException>(() => Cep.Criar(entrada));
    }
}
