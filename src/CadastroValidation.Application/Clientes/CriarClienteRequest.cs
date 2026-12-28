namespace CadastroValidation.Application.Clientes;

/// <summary>
/// Dados para cadastrar um cliente. As propriedades são anuláveis para que campos ausentes
/// sejam reportados pelo validador (com mensagens em português) e não pela desserialização.
/// </summary>
public sealed record CriarClienteRequest(
    string? Nome,
    string? Email,
    string? Cpf,
    string? Telefone,
    DateOnly? DataNascimento,
    string? Cep);
