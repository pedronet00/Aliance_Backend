using Aliance.Domain.Common;
using Aliance.Domain.Enums;

namespace Aliance.Domain.Entities.Membresia;

/// <summary>Linha do tempo do membro. Gerada pelas operações do próprio membro; não é editável.</summary>
public class MembroHistorico : TenantEntity
{
    public Guid MembroId { get; private set; }
    public TipoEventoMembro Tipo { get; private set; }
    public DateOnly Data { get; private set; }
    public string Descricao { get; private set; } = null!;

    private MembroHistorico() { }

    internal MembroHistorico(Guid igrejaId, Guid membroId, TipoEventoMembro tipo, string descricao, DateOnly data) : base(igrejaId)
    {
        MembroId = membroId;
        Tipo = tipo;
        Data = data;
        Descricao = Guard.Obrigatorio(descricao, "Descrição", 1000);
    }
}
