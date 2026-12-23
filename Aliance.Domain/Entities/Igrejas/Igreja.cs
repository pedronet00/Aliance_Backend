using Aliance.Domain.Common;
using Aliance.Domain.ValueObjects;

namespace Aliance.Domain.Entities.Igrejas;

/// <summary>
/// Tenant do sistema: a igreja (ministério/convenção local) com sua sede e congregações.
/// Todos os dados operacionais pertencem a uma igreja.
/// </summary>
public class Igreja : EntityBase
{
    public string Nome { get; private set; } = null!;
    public string? NomeCurto { get; private set; }
    public Cnpj? Cnpj { get; private set; }
    public Email? Email { get; private set; }
    public Telefone? Telefone { get; private set; }
    public Endereco? Endereco { get; private set; }
    public string? LogoUrl { get; private set; }
    public bool Ativa { get; private set; }

    private readonly List<Congregacao> _congregacoes = [];
    public IReadOnlyCollection<Congregacao> Congregacoes => _congregacoes;

    private Igreja() { }

    public Igreja(string nome, string? nomeCurto, string? cnpj, string? email, string? telefone, Endereco? endereco, string? logoUrl)
    {
        Ativa = true;
        Atualizar(nome, nomeCurto, cnpj, email, telefone, endereco, logoUrl);
    }

    /// <summary>Nome usado em e-mails e documentos: o curto, se houver.</summary>
    public string NomeExibicao => NomeCurto ?? Nome;

    public void Atualizar(string nome, string? nomeCurto, string? cnpj, string? email, string? telefone, Endereco? endereco, string? logoUrl)
    {
        Nome = Guard.Obrigatorio(nome, "Nome da igreja", 200);
        NomeCurto = Guard.Opcional(nomeCurto, "Nome curto", 80);
        Cnpj = Cnpj.CriarOpcional(cnpj);
        Email = Email.CriarOpcional(email);
        Telefone = Telefone.CriarOpcional(telefone);
        Endereco = endereco;
        LogoUrl = Guard.Url(logoUrl, "Logo");
    }

    /// <summary>Cria a congregação sede. Toda igreja tem exatamente uma sede.</summary>
    public Congregacao CriarSede(string? nomeSede)
    {
        if (_congregacoes.Any(c => c.EhSede))
            throw new DomainException("A igreja já possui uma sede.");

        // Cópia: owned types do EF não podem ser a mesma instância em dois donos.
        var sede = new Congregacao(Id, string.IsNullOrWhiteSpace(nomeSede) ? "Sede" : nomeSede, ehSede: true, Endereco is null ? null : Endereco with { }, Telefone?.Numero, Email?.Endereco, null);
        _congregacoes.Add(sede);
        return sede;
    }

    public void Inativar() => Ativa = false;
    public void Reativar() => Ativa = true;
}
