using CadastroValidation.Application.Common;

namespace CadastroValidation.Application.Clientes;

public interface IClienteService
{
    Task<Resultado<ClienteResponse>> CriarAsync(CriarClienteRequest request, CancellationToken cancellationToken);

    Task<Resultado<ClienteResponse>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ClienteResponse>> ListarAsync(CancellationToken cancellationToken);

    Task<Resultado<ClienteResponse>> AtualizarAsync(Guid id, AtualizarClienteRequest request, CancellationToken cancellationToken);

    Task<Resultado> RemoverAsync(Guid id, CancellationToken cancellationToken);
}
