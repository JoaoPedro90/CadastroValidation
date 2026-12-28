using FluentValidation;

namespace CadastroValidation.Application.Clientes.Validators;

public sealed class CriarClienteRequestValidator : AbstractValidator<CriarClienteRequest>
{
    public CriarClienteRequestValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Nome).NomeValido().WithName("Nome");
        RuleFor(x => x.Email).EmailValido().WithName("E-mail");
        RuleFor(x => x.Cpf).CpfValido().WithName("CPF");
        RuleFor(x => x.Telefone).TelefoneValido().WithName("Telefone");
        RuleFor(x => x.DataNascimento).DataNascimentoValida(timeProvider).WithName("Data de nascimento");
        RuleFor(x => x.Cep).CepValido().WithName("CEP");
    }
}
