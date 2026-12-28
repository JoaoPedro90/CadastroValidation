namespace CadastroValidation.Domain.Common;

internal static class Digitos
{
    /// <summary>
    /// Remove a máscara do valor, mantendo apenas dígitos. Retorna <c>null</c> se houver
    /// caracteres diferentes de dígitos e dos separadores permitidos.
    /// </summary>
    public static string? Extrair(string? valor, string separadoresPermitidos)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;
        }

        var resultado = new System.Text.StringBuilder(valor.Length);
        foreach (var c in valor.Trim())
        {
            if (char.IsAsciiDigit(c))
            {
                resultado.Append(c);
            }
            else if (!separadoresPermitidos.Contains(c))
            {
                return null;
            }
        }

        return resultado.ToString();
    }
}
