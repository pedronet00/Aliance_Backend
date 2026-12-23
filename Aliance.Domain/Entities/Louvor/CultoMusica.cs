using Aliance.Domain.Common;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Membresia;

namespace Aliance.Domain.Entities.Louvor;

/// <summary>Música no repertório (setlist) de um culto, na ordem de execução e no tom usado.</summary>
public class CultoMusica : TenantEntity
{
    public Guid CultoId { get; private set; }
    public Culto Culto { get; private set; } = null!;
    public Guid MusicaId { get; private set; }
    public Musica Musica { get; private set; } = null!;
    public int Ordem { get; private set; }
    public string? Tom { get; private set; }
    public Guid? MinistranteId { get; private set; }
    public Membro? Ministrante { get; private set; }
    public string? Observacao { get; private set; }

    private CultoMusica() { }

    /// <param name="jaNoRepertorio">A música já estava neste culto: continua valendo mesmo que tenha sido desativada depois.</param>
    public CultoMusica(Guid igrejaId, Guid cultoId, Musica musica, int ordem, string? tom, Guid? ministranteId, string? observacao,
        bool jaNoRepertorio = false) : base(igrejaId)
    {
        if (!musica.Ativa && !jaNoRepertorio)
            throw new DomainException($"A música '{musica.Titulo}' está inativa.");

        CultoId = Guard.Id(cultoId, "Culto");
        MusicaId = musica.Id;
        Ordem = ordem;
        Tom = Louvor.Tom.Normalizar(tom) ?? musica.TomOriginal;
        MinistranteId = Guard.IdOpcional(ministranteId);
        Observacao = Guard.Opcional(observacao, "Observação", 300);
    }
}
