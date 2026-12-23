namespace Aliance.Domain.Common;

/// <summary>Validações curtas e repetidas das entidades. Todas lançam <see cref="DomainException"/>.</summary>
public static class Guard
{
    public static string Obrigatorio(string? valor, string campo, int max)
    {
        var texto = valor?.Trim();

        if (string.IsNullOrEmpty(texto))
            throw new DomainException($"{campo} é obrigatório.");

        if (texto.Length > max)
            throw new DomainException($"{campo} não pode exceder {max} caracteres.");

        return texto;
    }

    public static string? Opcional(string? valor, string campo, int max)
    {
        var texto = valor?.Trim();

        if (string.IsNullOrEmpty(texto))
            return null;

        if (texto.Length > max)
            throw new DomainException($"{campo} não pode exceder {max} caracteres.");

        return texto;
    }

    /// <summary>Texto em que os espaços do começo têm significado (ex.: cifra): só apara o fim.</summary>
    public static string? OpcionalPreservandoInicio(string? valor, string campo, int max)
    {
        var texto = valor?.TrimEnd();

        if (string.IsNullOrEmpty(texto))
            return null;

        if (texto.Length > max)
            throw new DomainException($"{campo} não pode exceder {max} caracteres.");

        return texto;
    }

    public static Guid Id(Guid valor, string campo)
    {
        if (valor == Guid.Empty)
            throw new DomainException($"{campo} é obrigatório.");

        return valor;
    }

    public static Guid? IdOpcional(Guid? valor) => valor == Guid.Empty ? null : valor;

    public static TEnum EnumValido<TEnum>(TEnum valor, string campo) where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(valor))
            throw new DomainException($"{campo} inválido.");

        return valor;
    }

    public static TEnum? EnumValido<TEnum>(TEnum? valor, string campo) where TEnum : struct, Enum
        => valor is null ? null : EnumValido(valor.Value, campo);

    public static int? NaoNegativo(int? valor, string campo)
    {
        if (valor < 0)
            throw new DomainException($"{campo} não pode ser negativo.");

        return valor;
    }

    public static string? Url(string? valor, string campo)
    {
        var texto = Opcional(valor, campo, 500);

        if (texto is not null
            && !(Uri.TryCreate(texto, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)))
            throw new DomainException($"{campo} deve ser um endereço válido (http/https).");

        return texto;
    }
}
