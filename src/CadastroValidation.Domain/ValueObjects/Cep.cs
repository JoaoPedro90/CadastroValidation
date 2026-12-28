using CadastroValidation.Domain.Common;
using CadastroValidation.Domain.Exceptions;

namespace CadastroValidation.Domain.ValueObjects;

/// <summary>
/// CEP com 8 dígitos, armazenado sem máscara.
/// </summary>
public sealed record Cep
{
    public const int Tamanho = 8;

    private Cep(string valor) => Valor = valor;

    public string Valor { get; }

    public static Cep Criar(string? valor)
    {
        var digitos = Normalizar(valor);
        if (digitos is null || digitos.Length != Tamanho)
        {
            throw new DomainException("O CEP informado é inválido. Informe 8 dígitos.");
        }

        return new Cep(digitos);
    }

    public static bool EhValido(string? valor) => Normalizar(valor)?.Length == Tamanho;

    /// <summary>Aceita 12345-678, 12.345-678 ou 12345678 e devolve só os dígitos.</summary>
    public static string? Normalizar(string? valor) => Digitos.Extrair(valor, ".-");

    public override string ToString() => Valor;
}
