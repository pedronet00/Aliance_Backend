using Aliance.Domain.Common;

namespace Aliance.Domain.ValueObjects;

/// <summary>Endereço (owned type). Opcional nas entidades, mas, se informado, precisa de logradouro e cidade/UF.</summary>
public sealed record Endereco
{
    public string Logradouro { get; init; } = string.Empty;
    public string? Numero { get; init; }
    public string? Complemento { get; init; }
    public string? Bairro { get; init; }
    public string Cidade { get; init; } = string.Empty;
    public string Estado { get; init; } = string.Empty;
    public string? Cep { get; init; }

    private Endereco() { }

    public static Endereco Criar(string logradouro, string? numero, string? complemento, string? bairro, string cidade, string estado, string? cep)
    {
        var uf = Guard.Obrigatorio(estado, "UF", 2).ToUpperInvariant();
        if (uf.Length != 2)
            throw new DomainException("UF deve ter 2 letras.");

        var cepDigitos = cep is null ? null : new string(cep.Where(char.IsDigit).ToArray());
        if (!string.IsNullOrEmpty(cepDigitos) && cepDigitos.Length != 8)
            throw new DomainException("CEP deve ter 8 dígitos.");

        return new Endereco
        {
            Logradouro = Guard.Obrigatorio(logradouro, "Logradouro", 200),
            Numero = Guard.Opcional(numero, "Número", 20),
            Complemento = Guard.Opcional(complemento, "Complemento", 100),
            Bairro = Guard.Opcional(bairro, "Bairro", 100),
            Cidade = Guard.Obrigatorio(cidade, "Cidade", 100),
            Estado = uf,
            Cep = string.IsNullOrEmpty(cepDigitos) ? null : $"{cepDigitos[..5]}-{cepDigitos[5..]}"
        };
    }
}
