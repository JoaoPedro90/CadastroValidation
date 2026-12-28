namespace CadastroValidation.Application.Abstractions;

/// <summary>
/// Lançada pela persistência quando um índice único é violado (ex.: CPF ou e-mail
/// inseridos em concorrência, após a verificação prévia do caso de uso).
/// </summary>
public sealed class RegistroDuplicadoException : Exception
{
    public RegistroDuplicadoException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
