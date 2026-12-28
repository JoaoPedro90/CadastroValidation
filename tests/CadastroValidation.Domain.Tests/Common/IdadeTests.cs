using CadastroValidation.Domain.Common;

namespace CadastroValidation.Domain.Tests.Common;

public class IdadeTests
{
    [Theory]
    [InlineData("2008-06-15", "2026-06-15", 18)] // aniversário no dia
    [InlineData("2008-06-16", "2026-06-15", 17)] // véspera do aniversário
    [InlineData("2000-02-29", "2026-02-28", 25)] // nascido em 29/02, ano não bissexto
    [InlineData("2000-02-29", "2026-03-01", 26)]
    public void Calcular_DatasDiversas_RetornaIdadeEmAnosCompletos(string nascimento, string referencia, int esperado)
    {
        var idade = Idade.Calcular(DateOnly.Parse(nascimento), DateOnly.Parse(referencia));

        Assert.Equal(esperado, idade);
    }
}
