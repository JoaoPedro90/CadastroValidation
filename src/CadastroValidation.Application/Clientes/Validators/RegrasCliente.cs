using CadastroValidation.Domain.Common;
using CadastroValidation.Domain.Entities;
using CadastroValidation.Domain.ValueObjects;
using FluentValidation;

namespace CadastroValidation.Application.Clientes.Validators;

/// <summary>
/// Regras de validação compartilhadas entre cadastro e atualização de clientes.
/// </summary>
internal static class RegrasCliente
{
    public static IRuleBuilderOptions<T, string?> NomeValido<T>(this IRuleBuilderInitial<T, string?> regra) =>
        regra
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .Must(nome => nome!.Trim().Length is >= Cliente.NomeTamanhoMinimo and <= Cliente.NomeTamanhoMaximo)
            .WithMessage($"O nome deve ter entre {Cliente.NomeTamanhoMinimo} e {Cliente.NomeTamanhoMaximo} caracteres.");

    public static IRuleBuilderOptions<T, string?> EmailValido<T>(this IRuleBuilderInitial<T, string?> regra) =>
        regra
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .MaximumLength(Email.TamanhoMaximo).WithMessage($"O e-mail deve ter no máximo {Email.TamanhoMaximo} caracteres.")
            .Must(Email.EhValido).WithMessage("O e-mail informado é inválido.");

    public static IRuleBuilderOptions<T, string?> CpfValido<T>(this IRuleBuilderInitial<T, string?> regra) =>
        regra
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O CPF é obrigatório.")
            .Must(Cpf.EhValido).WithMessage("O CPF informado é inválido.");

    public static IRuleBuilderOptions<T, string?> TelefoneValido<T>(this IRuleBuilderInitial<T, string?> regra) =>
        regra
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O telefone é obrigatório.")
            .Must(Telefone.EhValido)
            .WithMessage("O telefone informado é inválido. Informe DDD + número (10 dígitos para fixo ou 11 para celular).");

    public static IRuleBuilderOptions<T, string?> CepValido<T>(this IRuleBuilderInitial<T, string?> regra) =>
        regra
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O CEP é obrigatório.")
            .Must(Cep.EhValido).WithMessage("O CEP informado é inválido. Informe 8 dígitos.");

    public static IRuleBuilderOptions<T, DateOnly?> DataNascimentoValida<T>(
        this IRuleBuilderInitial<T, DateOnly?> regra,
        TimeProvider timeProvider) =>
        regra
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("A data de nascimento é obrigatória.")
            .Must(data => data!.Value < Hoje(timeProvider))
            .WithMessage("A data de nascimento deve estar no passado.")
            .Must(data => Idade.Calcular(data!.Value, Hoje(timeProvider)) >= Idade.Minima)
            .WithMessage($"O cliente deve ter pelo menos {Idade.Minima} anos.");

    private static DateOnly Hoje(TimeProvider timeProvider) =>
        DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
}
