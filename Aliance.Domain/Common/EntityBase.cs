namespace Aliance.Domain.Common;

/// <summary>
/// Base de todas as entidades: id gerado no cliente (Guid v7, ordenável, bom para índice)
/// e campos de auditoria preenchidos pelo DbContext no SaveChanges (sempre em UTC).
/// </summary>
public abstract class EntityBase
{
    public Guid Id { get; protected set; } = Guid.CreateVersion7();

    public DateTime DataCriacao { get; set; }
    public DateTime? DataAlteracao { get; set; }

    public Guid? IdUsuarioCriacao { get; set; }
    public Guid? IdUsuarioAlteracao { get; set; }
}
