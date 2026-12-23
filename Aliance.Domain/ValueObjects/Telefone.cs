using Aliance.Domain.Common;
using System.Text.RegularExpressions;

namespace Aliance.Domain.ValueObjects;

public sealed partial class Telefone : IEquatable<Telefone>
{
    /// <summary>Somente dígitos, com DDD (10 ou 11 dígitos).</summary>
    public string Numero { get; }

    private Telefone(string numero) => Numero = numero;

    public static Telefone Criar(string input)
    {
        var digitos = NaoDigitos().Replace(input ?? string.Empty, "");

        if (digitos.StartsWith("55") && digitos.Length is 12 or 13)
            digitos = digitos[2..];

        if (digitos.Length is not (10 or 11))
            throw new DomainException($"Telefone inválido: '{input}'. Informe com DDD.");

        return new Telefone(digitos);
    }

    public static Telefone? CriarOpcional(string? input) => string.IsNullOrWhiteSpace(input) ? null : Criar(input);

    [GeneratedRegex(@"\D")]
    private static partial Regex NaoDigitos();

    public bool Equals(Telefone? other) => other is not null && Numero == other.Numero;
    public override bool Equals(object? obj) => Equals(obj as Telefone);
    public override int GetHashCode() => Numero.GetHashCode();
    public override string ToString() => Numero;
}
