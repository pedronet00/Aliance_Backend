using Aliance.Domain.Common;
using Aliance.Domain.ValueObjects;

namespace Aliance.Domain.Entities.Cultos;

/// <summary>Visitante registrado em um culto. Pode ser convertido em cadastro (Membro com situação Visitante).</summary>
public class CultoVisitante : TenantEntity
{
    public Guid CultoId { get; private set; }
    public string Nome { get; private set; } = null!;
    public Telefone? Telefone { get; private set; }
    public Email? Email { get; private set; }
    public string? ComoConheceu { get; private set; }
    public string? Observacao { get; private set; }

    /// <summary>Cadastro gerado a partir deste visitante.</summary>
    public Guid? MembroId { get; private set; }

    private CultoVisitante() { }

    internal CultoVisitante(Guid igrejaId, Guid cultoId, string nome, string? telefone, string? email, string? comoConheceu, string? observacao)
        : base(igrejaId)
    {
        CultoId = cultoId;
        Nome = Guard.Obrigatorio(nome, "Nome do visitante", 200);
        Telefone = Telefone.CriarOpcional(telefone);
        Email = Email.CriarOpcional(email);
        ComoConheceu = Guard.Opcional(comoConheceu, "Como conheceu", 200);
        Observacao = Guard.Opcional(observacao, "Observação", 500);
    }

    public void VincularCadastro(Guid membroId)
    {
        if (MembroId is not null)
            throw new DomainException("Este visitante já possui cadastro.");

        MembroId = membroId;
    }
}
