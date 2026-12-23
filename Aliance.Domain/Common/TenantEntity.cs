namespace Aliance.Domain.Common;

/// <summary>Entidade que pertence a uma igreja (tenant). O DbContext aplica filtro global por IgrejaId.</summary>
public interface ITenantEntity
{
    Guid IgrejaId { get; }
}

public abstract class TenantEntity : EntityBase, ITenantEntity
{
    public Guid IgrejaId { get; protected set; }

    protected TenantEntity() { }

    protected TenantEntity(Guid igrejaId)
    {
        if (igrejaId == Guid.Empty)
            throw new DomainException("O registro deve pertencer a uma igreja.");

        IgrejaId = igrejaId;
    }
}
