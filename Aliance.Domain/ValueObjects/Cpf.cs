using Aliance.Domain.Common;
using System.Text.RegularExpressions;

namespace Aliance.Domain.ValueObjects;

public sealed partial class Cpf : IEquatable<Cpf>
{
    /// <summary>Formato normalizado: 000.000.000-00</summary>
    public string Valor { get; }

    private Cpf(string valor) => Valor = valor;

    public static Cpf Criar(string input)
    {
        var digits = NaoDigitos().Replace(input ?? string.Empty, "");

        if (digits.Length != 11)
            throw new DomainException($"CPF inválido: '{input}'. Deve conter 11 dígitos.");

        if (digits.Distinct().Count() == 1 || !ValidarDigito(digits, 9) || !ValidarDigito(digits, 10))
            throw new DomainException($"CPF inválido: '{input}'.");

        return new Cpf($"{digits[..3]}.{digits[3..6]}.{digits[6..9]}-{digits[9..]}");
    }

    public static Cpf? CriarOpcional(string? input) => string.IsNullOrWhiteSpace(input) ? null : Criar(input);

    private static bool ValidarDigito(string digits, int posicao)
    {
        var soma = digits.Take(posicao).Select((c, i) => (c - '0') * (posicao + 1 - i)).Sum();
        var resto = soma % 11;
        return digits[posicao] - '0' == (resto < 2 ? 0 : 11 - resto);
    }

    [GeneratedRegex(@"\D")]
    private static partial Regex NaoDigitos();

    public bool Equals(Cpf? other) => other is not null && Valor == other.Valor;
    public override bool Equals(object? obj) => Equals(obj as Cpf);
    public override int GetHashCode() => Valor.GetHashCode();
    public override string ToString() => Valor;
}
