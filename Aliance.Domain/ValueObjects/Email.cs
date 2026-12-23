using Aliance.Domain.Common;
using System.Net.Mail;

namespace Aliance.Domain.ValueObjects;

public sealed class Email : IEquatable<Email>
{
    public string Endereco { get; }

    private Email(string endereco) => Endereco = endereco;

    public static Email Criar(string input)
    {
        var texto = input?.Trim().ToLowerInvariant() ?? string.Empty;

        if (texto.Length > 200 || !MailAddress.TryCreate(texto, out var mail) || mail.Address != texto || !texto.Contains('.'))
            throw new DomainException($"E-mail inválido: '{input}'.");

        return new Email(texto);
    }

    public static Email? CriarOpcional(string? input) => string.IsNullOrWhiteSpace(input) ? null : Criar(input);

    public bool Equals(Email? other) => other is not null && Endereco == other.Endereco;
    public override bool Equals(object? obj) => Equals(obj as Email);
    public override int GetHashCode() => Endereco.GetHashCode();
    public override string ToString() => Endereco;
}
