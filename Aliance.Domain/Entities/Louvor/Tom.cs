using Aliance.Domain.Common;
using System.Text.RegularExpressions;

namespace Aliance.Domain.Entities.Louvor;

/// <summary>Tom musical em notação de cifra: C, C#, Db, ..., B, com "m" opcional para menor (ex.: F#m).</summary>
public static partial class Tom
{
    public static string? Normalizar(string? tom)
    {
        var texto = tom?.Trim();
        if (string.IsNullOrEmpty(texto))
            return null;

        texto = char.ToUpperInvariant(texto[0]) + texto[1..];

        if (!Formato().IsMatch(texto))
            throw new DomainException($"Tom inválido: '{tom}'. Use a notação de cifra (ex.: G, F#m, Bb).");

        return texto;
    }

    [GeneratedRegex("^[A-G](#|b)?m?$")]
    private static partial Regex Formato();
}
