namespace CadastroValidation.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando uma invariante do domínio é violada.
/// </summary>
public sealed class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }
}
