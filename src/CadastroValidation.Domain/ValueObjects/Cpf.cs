using CadastroValidation.Domain.Common;
using CadastroValidation.Domain.Exceptions;

namespace CadastroValidation.Domain.ValueObjects;

/// <summary>
/// CPF válido, armazenado apenas com os 11 dígitos (sem máscara).
/// </summary>
public sealed record Cpf
{
    public const int Tamanho = 11;

    private Cpf(string valor) => Valor = valor;

    public string Valor { get; }

    /// <summary>CPF no formato 000.000.000-00.</summary>
    public string Formatado => $"{Valor[..3]}.{Valor[3..6]}.{Valor[6..9]}-{Valor[9..]}";

    public static Cpf Criar(string? valor)
    {
        var digitos = Normalizar(valor);
        if (digitos is null || !DigitosValidos(digitos))
        {
            throw new DomainException("O CPF informado é inválido.");
        }

        return new Cpf(digitos);
    }

    public static bool EhValido(string? valor)
    {
        var digitos = Normalizar(valor);
        return digitos is not null && DigitosValidos(digitos);
    }

    /// <summary>Aceita CPF com ou sem máscara (pontos, hífen e espaços) e devolve só os dígitos.</summary>
    public static string? Normalizar(string? valor) => Digitos.Extrair(valor, ".- ");

    private static bool DigitosValidos(string digitos)
    {
        if (digitos.Length != Tamanho)
        {
            return false;
        }

        // Sequências repetidas (000.000.000-00, 111.111.111-11...) passam no cálculo, mas são inválidas.
        if (digitos.All(c => c == digitos[0]))
        {
            return false;
        }

        return CalcularDigito(digitos, 9) == digitos[9] - '0'
            && CalcularDigito(digitos, 10) == digitos[10] - '0';
    }

    private static int CalcularDigito(string digitos, int quantidade)
    {
        var soma = 0;
        var peso = quantidade + 1;
        for (var i = 0; i < quantidade; i++)
        {
            soma += (digitos[i] - '0') * peso--;
        }

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    public override string ToString() => Valor;
}
