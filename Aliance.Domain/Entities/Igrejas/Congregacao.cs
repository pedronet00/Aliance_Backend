using Aliance.Domain.Common;
using Aliance.Domain.ValueObjects;

namespace Aliance.Domain.Entities.Igrejas;

/// <summary>Sede ou congregação (filial) de uma igreja. Membros, cultos, locais e classes de EBD ficam numa congregação.</summary>
public class Congregacao : TenantEntity
{
    public string Nome { get; private set; } = null!;
    public bool EhSede { get; private set; }
    public Endereco? Endereco { get; private set; }
    public Telefone? Telefone { get; private set; }
    public Email? Email { get; private set; }
    public DateOnly? DataFundacao { get; private set; }

    /// <summary>Pastor/dirigente responsável (membro da igreja).</summary>
    public Guid? DirigenteId { get; private set; }

    public bool Ativa { get; private set; }

    public Igreja Igreja { get; private set; } = null!;

    private Congregacao() { }

    public Congregacao(Guid igrejaId, string nome, bool ehSede, Endereco? endereco, string? telefone, string? email, DateOnly? dataFundacao)
        : base(igrejaId)
    {
        EhSede = ehSede;
        Ativa = true;
        Atualizar(nome, endereco, telefone, email, dataFundacao);
    }

    public void Atualizar(string nome, Endereco? endereco, string? telefone, string? email, DateOnly? dataFundacao)
    {
        Nome = Guard.Obrigatorio(nome, "Nome da congregação", 150);
        Endereco = endereco;
        Telefone = Telefone.CriarOpcional(telefone);
        Email = Email.CriarOpcional(email);
        DataFundacao = dataFundacao;
    }

    public void DefinirDirigente(Guid? membroId) => DirigenteId = Guard.IdOpcional(membroId);

    public void Inativar()
    {
        if (EhSede)
            throw new DomainException("A sede não pode ser inativada.");

        Ativa = false;
    }

    public void Reativar() => Ativa = true;
}
