namespace CadastroValidation.Domain.Common;

public static class Idade
{
    public const int Minima = 18;

    /// <summary>Calcula a idade em anos completos na data de referência.</summary>
    public static int Calcular(DateOnly dataNascimento, DateOnly dataReferencia)
    {
        var idade = dataReferencia.Year - dataNascimento.Year;
        if (dataNascimento > dataReferencia.AddYears(-idade))
        {
            idade--;
        }

        return idade;
    }
}
