using Aliance.Domain.Common;
using Aliance.Domain.Enums;

namespace Aliance.Domain.Entities.Membresia;

/// <summary>
/// Relação familiar entre dois membros, gravada nos dois sentidos
/// (ex.: A é Responsável de B ⇔ B é Filho de A), para consultar a família de qualquer um.
/// </summary>
public class VinculoFamiliar : TenantEntity
{
    public Guid MembroId { get; private set; }
    public Guid ParenteId { get; private set; }
    public Membro Parente { get; private set; } = null!;

    /// <summary>O que o parente é do membro (ex.: Parente é Cônjuge do membro).</summary>
    public Parentesco Parentesco { get; private set; }

    private VinculoFamiliar() { }

    private VinculoFamiliar(Guid igrejaId, Guid membroId, Guid parenteId, Parentesco parentesco) : base(igrejaId)
    {
        MembroId = membroId;
        ParenteId = parenteId;
        Parentesco = parentesco;
    }

    public static (VinculoFamiliar Ida, VinculoFamiliar Volta) Criar(Membro membro, Membro parente, Parentesco parentesco)
    {
        Guard.EnumValido(parentesco, "Parentesco");

        if (membro.Id == parente.Id)
            throw new DomainException("Um membro não pode ser parente de si mesmo.");

        var inverso = parentesco switch
        {
            Parentesco.Filho => Parentesco.Responsavel,
            Parentesco.Responsavel => Parentesco.Filho,
            _ => parentesco
        };

        return (new VinculoFamiliar(membro.IgrejaId, membro.Id, parente.Id, parentesco),
                new VinculoFamiliar(membro.IgrejaId, parente.Id, membro.Id, inverso));
    }
}
