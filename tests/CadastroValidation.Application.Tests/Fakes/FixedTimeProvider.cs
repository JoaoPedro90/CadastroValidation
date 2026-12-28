namespace CadastroValidation.Application.Tests.Fakes;

/// <summary>Relógio fixo para testes determinísticos.</summary>
public sealed class FixedTimeProvider(DateTimeOffset agora) : TimeProvider
{
    public static readonly DateTimeOffset Padrao = new(2026, 6, 15, 12, 0, 0, TimeSpan.Zero);

    public FixedTimeProvider()
        : this(Padrao)
    {
    }

    public override DateTimeOffset GetUtcNow() => agora;
}
