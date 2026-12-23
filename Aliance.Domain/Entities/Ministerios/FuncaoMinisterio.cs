using Aliance.Domain.Common;

namespace Aliance.Domain.Entities.Ministerios;

public class FuncaoMinisterio : TenantEntity
{
    public Guid MinisterioId { get; private set; }
    public string Nome { get; private set; } = null!;
    public bool Ativa { get; private set; }

    private FuncaoMinisterio() { }

    internal FuncaoMinisterio(Guid igrejaId, Guid ministerioId, string nome) : base(igrejaId)
    {
        MinisterioId = ministerioId;
        Nome = nome;
        Ativa = true;
    }

    internal void Desativar() => Ativa = false;
}
