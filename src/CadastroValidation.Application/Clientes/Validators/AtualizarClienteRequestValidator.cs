using FluentValidation;

namespace CadastroValidation.Application.Clientes.Validators;

public sealed class AtualizarClienteRequestValidator : AbstractValidator<AtualizarClienteRequest>
{
    public AtualizarClienteRequestValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Nome).NomeValido().WithName("Nome");
        RuleFor(x => x.Email).EmailValido().WithName("E-mail");
        RuleFor(x => x.Telefone).TelefoneValido().WithName("Telefone");
        RuleFor(x => x.DataNascimento).DataNascimentoValida(timeProvider).WithName("Data de nascimento");
        RuleFor(x => x.Cep).CepValido().WithName("CEP");
    }
}
