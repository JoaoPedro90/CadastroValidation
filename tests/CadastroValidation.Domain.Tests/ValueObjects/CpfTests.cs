using CadastroValidation.Domain.Exceptions;
using CadastroValidation.Domain.ValueObjects;

namespace CadastroValidation.Domain.Tests.ValueObjects;

public class CpfTests
{
    [Theory]
    [InlineData("52998224725", "52998224725")]
    [InlineData("529.982.247-25", "52998224725")]
    [InlineData(" 111.444.777-35 ", "11144477735")]
    [InlineData("123.456.789-09", "12345678909")]
    public void Criar_CpfValidoComOuSemMascara_NormalizaParaSomenteDigitos(string entrada, string esperado)
    {
        var cpf = Cpf.Criar(entrada);

        Assert.Equal(esperado, cpf.Valor);
    }

    [Theory]
    [InlineData("52998224724")] // segundo dígito verificador errado
    [InlineData("52998224735")] // primeiro dígito verificador errado
    [InlineData("00000000000")]
    [InlineData("11111111111")]
    [InlineData("999.999.999-99")]
    [InlineData("5299822472")] // 10 dígitos
    [InlineData("529982247255")] // 12 dígitos
    [InlineData("529.982.247-2a")]
    [InlineData("529/982/247-25")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Criar_CpfInvalido_LancaDomainException(string? entrada)
    {
        var ex = Assert.Throws<DomainException>(() => Cpf.Criar(entrada));

        Assert.Equal("O CPF informado é inválido.", ex.Message);
    }

    [Theory]
    [InlineData("529.982.247-25", true)]
    [InlineData("52998224724", false)]
    [InlineData("22222222222", false)]
    public void EhValido_DiversosCpfs_RetornaEsperado(string entrada, bool esperado)
    {
        Assert.Equal(esperado, Cpf.EhValido(entrada));
    }

    [Fact]
    public void Formatado_CpfValido_RetornaComMascara()
    {
        Assert.Equal("529.982.247-25", Cpf.Criar("52998224725").Formatado);
    }

    [Fact]
    public void Igualdade_MesmoCpfComMascarasDiferentes_SaoIguais()
    {
        Assert.Equal(Cpf.Criar("529.982.247-25"), Cpf.Criar("52998224725"));
    }
}
