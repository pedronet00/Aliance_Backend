using Aliance.Domain.Common;
using Aliance.Domain.Entities.Membresia;

namespace Aliance.Domain.Entities.Ebd;

public class PresencaEbd : TenantEntity
{
    public Guid AulaEbdId { get; private set; }
    public Guid MembroId { get; private set; }
    public Membro Membro { get; private set; } = null!;
    public bool Presente { get; private set; }
    public bool TrouxeBiblia { get; private set; }
    public bool TrouxeRevista { get; private set; }

    private PresencaEbd() { }

    internal PresencaEbd(Guid igrejaId, Guid aulaId, Guid membroId, bool presente, bool trouxeBiblia, bool trouxeRevista) : base(igrejaId)
    {
        AulaEbdId = aulaId;
        MembroId = membroId;
        Atualizar(presente, trouxeBiblia, trouxeRevista);
    }

    internal void Atualizar(bool presente, bool trouxeBiblia, bool trouxeRevista)
    {
        Presente = presente;
        TrouxeBiblia = presente && trouxeBiblia;
        TrouxeRevista = presente && trouxeRevista;
    }
}
