using CadastroValidation.Application.Abstractions;
using CadastroValidation.Application.Common;
using CadastroValidation.Domain.Entities;
using CadastroValidation.Domain.ValueObjects;
using FluentValidation;
using FluentValidation.Results;

namespace CadastroValidation.Application.Clientes;

public sealed class ClienteService(
    IClienteRepository repository,
    IValidator<CriarClienteRequest> criarValidator,
    IValidator<AtualizarClienteRequest> atualizarValidator,
    TimeProvider timeProvider) : IClienteService
{
    public const string MensagemCpfDuplicado = "Já existe um cliente cadastrado com este CPF.";
    public const string MensagemEmailDuplicado = "Já existe um cliente cadastrado com este e-mail.";
    public const string MensagemNaoEncontrado = "Cliente não encontrado.";

    public async Task<Resultado<ClienteResponse>> CriarAsync(CriarClienteRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validacao = await criarValidator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
        {
            return ErroDeValidacao(validacao);
        }

        var cpf = Cpf.Criar(request.Cpf);
        var email = Email.Criar(request.Email);

        if (await repository.ExisteCpfAsync(cpf, cancellationToken))
        {
            return Erro.Conflito(nameof(request.Cpf), MensagemCpfDuplicado);
        }

        if (await repository.ExisteEmailAsync(email, null, cancellationToken))
        {
            return Erro.Conflito(nameof(request.Email), MensagemEmailDuplicado);
        }

        var cliente = Cliente.Criar(
            request.Nome!,
            email,
            cpf,
            Telefone.Criar(request.Telefone),
            request.DataNascimento!.Value,
            Cep.Criar(request.Cep),
            timeProvider.GetUtcNow().UtcDateTime);

        await repository.AdicionarAsync(cliente, cancellationToken);

        var conflito = await SalvarAsync(cancellationToken);
        return conflito ?? Resultado<ClienteResponse>.Ok(ClienteResponse.De(cliente));
    }

    public async Task<Resultado<ClienteResponse>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var cliente = await repository.ObterPorIdAsync(id, cancellationToken);
        return cliente is null
            ? Erro.NaoEncontrado(MensagemNaoEncontrado)
            : Resultado<ClienteResponse>.Ok(ClienteResponse.De(cliente));
    }

    public async Task<IReadOnlyList<ClienteResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        var clientes = await repository.ListarAsync(cancellationToken);
        return clientes.Select(ClienteResponse.De).ToList();
    }

    public async Task<Resultado<ClienteResponse>> AtualizarAsync(
        Guid id,
        AtualizarClienteRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validacao = await atualizarValidator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
        {
            return ErroDeValidacao(validacao);
        }

        var cliente = await repository.ObterPorIdAsync(id, cancellationToken);
        if (cliente is null)
        {
            return Erro.NaoEncontrado(MensagemNaoEncontrado);
        }

        var email = Email.Criar(request.Email);
        if (await repository.ExisteEmailAsync(email, id, cancellationToken))
        {
            return Erro.Conflito(nameof(request.Email), MensagemEmailDuplicado);
        }

        cliente.Atualizar(
            request.Nome!,
            email,
            Telefone.Criar(request.Telefone),
            request.DataNascimento!.Value,
            Cep.Criar(request.Cep),
            DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime));

        var conflito = await SalvarAsync(cancellationToken);
        return conflito ?? Resultado<ClienteResponse>.Ok(ClienteResponse.De(cliente));
    }

    public async Task<Resultado> RemoverAsync(Guid id, CancellationToken cancellationToken)
    {
        var cliente = await repository.ObterPorIdAsync(id, cancellationToken);
        if (cliente is null)
        {
            return Resultado.Falha(Erro.NaoEncontrado(MensagemNaoEncontrado));
        }

        repository.Remover(cliente);
        await repository.SalvarAlteracoesAsync(cancellationToken);
        return Resultado.Ok();
    }

    private async Task<Erro?> SalvarAsync(CancellationToken cancellationToken)
    {
        try
        {
            await repository.SalvarAlteracoesAsync(cancellationToken);
            return null;
        }
        catch (RegistroDuplicadoException)
        {
            // Corrida entre a verificação prévia e a gravação: o índice único do banco garante a regra.
            return new Erro(
                TipoErro.Conflito,
                "Já existe um cliente cadastrado com este CPF ou e-mail.",
                new Dictionary<string, string[]> { ["Cliente"] = ["Já existe um cliente cadastrado com este CPF ou e-mail."] });
        }
    }

    private static Erro ErroDeValidacao(ValidationResult validacao) =>
        Erro.Validacao(new Dictionary<string, string[]>(validacao.ToDictionary()));
}
