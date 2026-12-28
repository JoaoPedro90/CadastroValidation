using CadastroValidation.Domain.Common;
using CadastroValidation.Domain.Exceptions;
using CadastroValidation.Domain.ValueObjects;

namespace CadastroValidation.Domain.Entities;

public sealed class Cliente
{
    public const int NomeTamanhoMinimo = 3;
    public const int NomeTamanhoMaximo = 100;

    // Construtor exigido pelo EF Core.
    private Cliente()
    {
        Nome = null!;
        Email = null!;
        Cpf = null!;
        Telefone = null!;
        Cep = null!;
    }

    private Cliente(Guid id, Cpf cpf, DateTime dataCadastro)
        : this()
    {
        Id = id;
        Cpf = cpf;
        DataCadastro = dataCadastro;
    }

    public Guid Id { get; private set; }

    public string Nome { get; private set; }

    public Email Email { get; private set; }

    public Cpf Cpf { get; private set; }

    public Telefone Telefone { get; private set; }

    public DateOnly DataNascimento { get; private set; }

    public Cep Cep { get; private set; }

    /// <summary>Data/hora do cadastro em UTC.</summary>
    public DateTime DataCadastro { get; private set; }

    public static Cliente Criar(
        string nome,
        Email email,
        Cpf cpf,
        Telefone telefone,
        DateOnly dataNascimento,
        Cep cep,
        DateTime agoraUtc)
    {
        ArgumentNullException.ThrowIfNull(cpf);

        var cliente = new Cliente(Guid.NewGuid(), cpf, agoraUtc);
        cliente.DefinirDados(nome, email, telefone, dataNascimento, cep, DateOnly.FromDateTime(agoraUtc));
        return cliente;
    }

    /// <summary>
    /// Atualiza os dados cadastrais. O CPF é o documento de identificação do cliente e não pode ser alterado.
    /// </summary>
    public void Atualizar(
        string nome,
        Email email,
        Telefone telefone,
        DateOnly dataNascimento,
        Cep cep,
        DateOnly hoje) =>
        DefinirDados(nome, email, telefone, dataNascimento, cep, hoje);

    private void DefinirDados(
        string nome,
        Email email,
        Telefone telefone,
        DateOnly dataNascimento,
        Cep cep,
        DateOnly hoje)
    {
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(telefone);
        ArgumentNullException.ThrowIfNull(cep);

        var nomeNormalizado = nome?.Trim() ?? string.Empty;
        if (nomeNormalizado.Length is < NomeTamanhoMinimo or > NomeTamanhoMaximo)
        {
            throw new DomainException(
                $"O nome deve ter entre {NomeTamanhoMinimo} e {NomeTamanhoMaximo} caracteres.");
        }

        if (dataNascimento >= hoje)
        {
            throw new DomainException("A data de nascimento deve estar no passado.");
        }

        if (Idade.Calcular(dataNascimento, hoje) < Idade.Minima)
        {
            throw new DomainException($"O cliente deve ter pelo menos {Idade.Minima} anos.");
        }

        Nome = nomeNormalizado;
        Email = email;
        Telefone = telefone;
        DataNascimento = dataNascimento;
        Cep = cep;
    }
}
