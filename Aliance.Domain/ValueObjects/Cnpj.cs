using Aliance.Domain.Common;
using System.Text.RegularExpressions;

namespace Aliance.Domain.ValueObjects;

public sealed partial class Cnpj : IEquatable<Cnpj>
{
    /// <summary>Formato normalizado: 00.000.000/0000-00</summary>
    public string Valor { get; }

    private Cnpj(string valor) => Valor = valor;

    private static readonly int[] Pesos1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] Pesos2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    public static Cnpj Criar(string input)
    {
        var d = NaoDigitos().Replace(input ?? string.Empty, "");

        if (d.Length != 14 || d.Distinct().Count() == 1 || !Digito(d, Pesos1, 12) || !Digito(d, Pesos2, 13))
            throw new DomainException($"CNPJ inválido: '{input}'.");

        return new Cnpj($"{d[..2]}.{d[2..5]}.{d[5..8]}/{d[8..12]}-{d[12..]}");
    }

    public static Cnpj? CriarOpcional(string? input) => string.IsNullOrWhiteSpace(input) ? null : Criar(input);

    private static bool Digito(string d, int[] pesos, int posicao)
    {
        var soma = pesos.Select((p, i) => (d[i] - '0') * p).Sum();
        var resto = soma % 11;
        return d[posicao] - '0' == (resto < 2 ? 0 : 11 - resto);
    }

    [GeneratedRegex(@"\D")]
    private static partial Regex NaoDigitos();

    public bool Equals(Cnpj? other) => other is not null && Valor == other.Valor;
    public override bool Equals(object? obj) => Equals(obj as Cnpj);
    public override int GetHashCode() => Valor.GetHashCode();
    public override string ToString() => Valor;
}
