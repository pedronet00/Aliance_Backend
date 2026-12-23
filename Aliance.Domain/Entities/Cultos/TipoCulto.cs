using Aliance.Domain.Common;
using System.Text.RegularExpressions;

namespace Aliance.Domain.Entities.Cultos;

/// <summary>Tipo de culto (Celebração, Santa Ceia, Oração, Jovens...). Cadastro por igreja.</summary>
public partial class TipoCulto : TenantEntity
{
    public string Nome { get; private set; } = null!;

    /// <summary>Cor em hexadecimal (#RRGGBB) para o calendário.</summary>
    public string? Cor { get; private set; }

    public bool Ativo { get; private set; }

    private TipoCulto() { }

    public TipoCulto(Guid igrejaId, string nome, string? cor) : base(igrejaId)
    {
        Ativo = true;
        Atualizar(nome, cor);
    }

    public void Atualizar(string nome, string? cor)
    {
        Nome = Guard.Obrigatorio(nome, "Nome do tipo de culto", 80);
        cor = Guard.Opcional(cor, "Cor", 7);

        if (cor is not null && !CorHex().IsMatch(cor))
            throw new DomainException("A cor deve estar no formato #RRGGBB.");

        Cor = cor?.ToUpperInvariant();
    }

    public void AlterarStatus(bool ativo) => Ativo = ativo;

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex CorHex();
}
