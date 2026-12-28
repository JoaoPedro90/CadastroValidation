using CadastroValidation.Domain.Entities;
using CadastroValidation.Domain.ValueObjects;

namespace CadastroValidation.Application.Abstractions;

public interface IClienteRepository
{
    Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken cancellationToken);

    Task<bool> ExisteCpfAsync(Cpf cpf, CancellationToken cancellationToken);

    /// <param name="ignorarId">Id do cliente a desconsiderar (usado na atualização).</param>
    Task<bool> ExisteEmailAsync(Email email, Guid? ignorarId, CancellationToken cancellationToken);

    Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken);

    void Remover(Cliente cliente);

    /// <summary>Persiste as alterações pendentes.</summary>
    /// <exception cref="RegistroDuplicadoException">Violação de índice único (CPF ou e-mail).</exception>
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}
