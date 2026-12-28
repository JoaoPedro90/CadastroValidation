using CadastroValidation.Domain.Entities;
using CadastroValidation.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CadastroValidation.Infrastructure.Persistence.Configurations;

internal sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Nome)
            .HasMaxLength(Cliente.NomeTamanhoMaximo)
            .IsRequired();

        builder.Property(c => c.Email)
            .HasConversion(email => email.Valor, valor => Email.Criar(valor))
            .HasMaxLength(Email.TamanhoMaximo)
            .IsRequired();

        builder.Property(c => c.Cpf)
            .HasConversion(cpf => cpf.Valor, valor => Cpf.Criar(valor))
            .HasMaxLength(Cpf.Tamanho)
            .IsFixedLength()
            .IsUnicode(false)
            .IsRequired();

        builder.Property(c => c.Telefone)
            .HasConversion(telefone => telefone.Valor, valor => Telefone.Criar(valor))
            .HasMaxLength(11)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(c => c.Cep)
            .HasConversion(cep => cep.Valor, valor => Cep.Criar(valor))
            .HasMaxLength(Cep.Tamanho)
            .IsFixedLength()
            .IsUnicode(false)
            .IsRequired();

        builder.Property(c => c.DataNascimento).IsRequired();
        builder.Property(c => c.DataCadastro).IsRequired();

        builder.HasIndex(c => c.Cpf).IsUnique();
        builder.HasIndex(c => c.Email).IsUnique();
    }
}
