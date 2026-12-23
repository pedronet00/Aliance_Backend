using Aliance.Domain.Common;
using Aliance.Domain.Entities.Membresia;

namespace Aliance.Domain.Entities.Ebd;

public class MatriculaEbd : TenantEntity
{
    public Guid ClasseEbdId { get; private set; }
    public Guid MembroId { get; private set; }
    public Membro Membro { get; private set; } = null!;
    public DateOnly DataMatricula { get; private set; }
    public DateOnly? DataSaida { get; private set; }
    public bool Ativa { get; private set; }

    private MatriculaEbd() { }

    internal MatriculaEbd(Guid igrejaId, Guid classeId, Guid membroId, DateOnly data) : base(igrejaId)
    {
        ClasseEbdId = classeId;
        MembroId = membroId;
        DataMatricula = data;
        Ativa = true;
    }

    internal void Encerrar()
    {
        Ativa = false;
        DataSaida = FusoBrasilia.Hoje;
    }

    /// <summary>O aluno fazia parte da classe nesta data (o dia da saída já não conta).</summary>
    public bool VigenteEm(DateOnly data) => DataMatricula <= data && (DataSaida is null || DataSaida > data);
}
