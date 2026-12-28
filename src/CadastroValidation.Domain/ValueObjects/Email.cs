using System.Text.RegularExpressions;
using CadastroValidation.Domain.Exceptions;

namespace CadastroValidation.Domain.ValueObjects;

/// <summary>
/// Endereço de e-mail válido, normalizado (sem espaços nas pontas e em minúsculas).
/// </summary>
public sealed partial record Email
{
    public const int TamanhoMaximo = 254;

    private Email(string valor) => Valor = valor;

    public string Valor { get; }

    public static Email Criar(string? valor)
    {
        var normalizado = Normalizar(valor);
        if (normalizado is null || !FormatoValido(normalizado))
        {
            throw new DomainException("O e-mail informado é inválido.");
        }

        return new Email(normalizado);
    }

    public static bool EhValido(string? valor)
    {
        var normalizado = Normalizar(valor);
        return normalizado is not null && FormatoValido(normalizado);
    }

    public static string? Normalizar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim().ToLowerInvariant();

    private static bool FormatoValido(string valor) =>
        valor.Length <= TamanhoMaximo && FormatoRegex().IsMatch(valor);

    // parte-local@dominio.tld — sem espaços, com domínio contendo ao menos um ponto e TLD de 2+ letras.
    [GeneratedRegex(@"^[a-z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?(?:\.[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?)*\.[a-z]{2,}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex FormatoRegex();

    public override string ToString() => Valor;
}
