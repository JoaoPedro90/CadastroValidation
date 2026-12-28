using CadastroValidation.Application.Abstractions;
using CadastroValidation.Domain.Entities;
using CadastroValidation.Domain.ValueObjects;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CadastroValidation.Infrastructure.Persistence.Repositories;

internal sealed class ClienteRepository(AppDbContext context) : IClienteRepository
{
    // Códigos do SQL Server para violação de índice único / chave única.
    private const int SqlServerIndiceUnicoDuplicado = 2601;
    private const int SqlServerRestricaoUnicaDuplicada = 2627;

    public Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Clientes.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken cancellationToken) =>
        await context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync(cancellationToken);

    public Task<bool> ExisteCpfAsync(Cpf cpf, CancellationToken cancellationToken) =>
        context.Clientes.AnyAsync(c => c.Cpf == cpf, cancellationToken);

    public Task<bool> ExisteEmailAsync(Email email, Guid? ignorarId, CancellationToken cancellationToken) =>
        context.Clientes.AnyAsync(
            c => c.Email == email && (ignorarId == null || c.Id != ignorarId),
            cancellationToken);

    public async Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken) =>
        await context.Clientes.AddAsync(cliente, cancellationToken);

    public void Remover(Cliente cliente) => context.Clientes.Remove(cliente);

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException
        {
            Number: SqlServerIndiceUnicoDuplicado or SqlServerRestricaoUnicaDuplicada,
        })
        {
            throw new RegistroDuplicadoException("Registro duplicado (CPF ou e-mail).", ex);
        }
    }
}
