using CadastroValidation.Domain.Entities;

namespace CadastroValidation.Application.Clientes;

public sealed record ClienteResponse(
    Guid Id,
    string Nome,
    string Email,
    string Cpf,
    string Telefone,
    DateOnly DataNascimento,
    string Cep,
    DateTime DataCadastro)
{
    public static ClienteResponse De(Cliente cliente) => new(
        cliente.Id,
        cliente.Nome,
        cliente.Email.Valor,
        cliente.Cpf.Valor,
        cliente.Telefone.Valor,
        cliente.DataNascimento,
        cliente.Cep.Valor,
        cliente.DataCadastro);
}
