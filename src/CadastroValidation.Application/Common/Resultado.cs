namespace CadastroValidation.Application.Common;

public enum TipoErro
{
    Validacao,
    NaoEncontrado,
    Conflito,
}

/// <summary>
/// Erro de um caso de uso. <see cref="Erros"/> segue o formato de
/// <c>ValidationProblemDetails.Errors</c> (campo → mensagens).
/// </summary>
public sealed record Erro(TipoErro Tipo, string Mensagem, IReadOnlyDictionary<string, string[]> Erros)
{
    public static Erro Validacao(IReadOnlyDictionary<string, string[]> erros) =>
        new(TipoErro.Validacao, "Um ou mais campos são inválidos.", erros);

    public static Erro NaoEncontrado(string mensagem) =>
        new(TipoErro.NaoEncontrado, mensagem, new Dictionary<string, string[]>());

    public static Erro Conflito(string campo, string mensagem) =>
        new(TipoErro.Conflito, mensagem, new Dictionary<string, string[]> { [campo] = [mensagem] });
}

public class Resultado
{
    protected Resultado(Erro? erro) => Erro = erro;

    public Erro? Erro { get; }

    public bool Sucesso => Erro is null;

    public static Resultado Ok() => new(null);

    public static Resultado Falha(Erro erro) => new(erro);
}

public sealed class Resultado<T> : Resultado
{
    private Resultado(T? valor, Erro? erro)
        : base(erro) => Valor = valor;

    public T? Valor { get; }

    public static Resultado<T> Ok(T valor) => new(valor, null);

    public static new Resultado<T> Falha(Erro erro) => new(default, erro);

    public static implicit operator Resultado<T>(Erro erro) => Falha(erro);
}
