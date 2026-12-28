using CadastroValidation.Domain.Common;
using CadastroValidation.Domain.Exceptions;

namespace CadastroValidation.Domain.ValueObjects;

/// <summary>
/// Telefone brasileiro com DDD: 10 dígitos (fixo) ou 11 dígitos (celular, iniciando com 9 após o DDD).
/// Armazenado apenas com dígitos.
/// </summary>
public sealed record Telefone
{
    private Telefone(string valor) => Valor = valor;

    public string Valor { get; }

    public static Telefone Criar(string? valor)
    {
        var digitos = Normalizar(valor);
        if (digitos is null || !DigitosValidos(digitos))
        {
            throw new DomainException("O telefone informado é inválido. Informe DDD + número (10 ou 11 dígitos).");
        }

        return new Telefone(digitos);
    }

    public static bool EhValido(string? valor)
    {
        var digitos = Normalizar(valor);
        return digitos is not null && DigitosValidos(digitos);
    }

    /// <summary>Aceita máscaras como (11) 98765-4321 e devolve só os dígitos.</summary>
    public static string? Normalizar(string? valor) => Digitos.Extrair(valor, "()- ");

    private static bool DigitosValidos(string digitos)
    {
        if (digitos.Length is not (10 or 11))
        {
            return false;
        }

        // DDDs brasileiros vão de 11 a 99 (nenhum começa ou termina com 0).
        if (digitos[0] == '0' || digitos[1] == '0')
        {
            return false;
        }

        // Celulares (11 dígitos) começam com 9 após o DDD.
        return digitos.Length == 10 || digitos[2] == '9';
    }

    public override string ToString() => Valor;
}
