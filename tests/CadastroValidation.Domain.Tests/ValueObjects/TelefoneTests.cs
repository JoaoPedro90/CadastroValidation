using CadastroValidation.Domain.Exceptions;
using CadastroValidation.Domain.ValueObjects;

namespace CadastroValidation.Domain.Tests.ValueObjects;

public class TelefoneTests
{
    [Theory]
    [InlineData("(11) 98765-4321", "11987654321")]
    [InlineData("11987654321", "11987654321")]
    [InlineData("(21) 3456-7890", "2134567890")]
    [InlineData("2134567890", "2134567890")]
    public void Criar_TelefoneValido_NormalizaParaSomenteDigitos(string entrada, string esperado)
    {
        Assert.Equal(esperado, Telefone.Criar(entrada).Valor);
    }

    [Theory]
    [InlineData("123456789")] // 9 dígitos
    [InlineData("119876543210")] // 12 dígitos
    [InlineData("01987654321")] // DDD iniciando com 0
    [InlineData("10987654321")] // DDD terminando com 0
    [InlineData("11887654321")] // celular sem o 9
    [InlineData("(11) 9876a-4321")]
    [InlineData("")]
    [InlineData(null)]
    public void Criar_TelefoneInvalido_LancaDomainException(string? entrada)
    {
        Assert.Throws<DomainException>(() => Telefone.Criar(entrada));
    }
}
