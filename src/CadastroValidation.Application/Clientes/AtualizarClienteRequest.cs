namespace CadastroValidation.Application.Clientes;

/// <summary>
/// Dados para atualizar um cliente. O CPF não faz parte da atualização: é o documento de
/// identificação do cliente e é imutável após o cadastro.
/// </summary>
public sealed record AtualizarClienteRequest(
    string? Nome,
    string? Email,
    string? Telefone,
    DateOnly? DataNascimento,
    string? Cep);
