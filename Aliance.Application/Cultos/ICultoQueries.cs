namespace Aliance.Application.Cultos;

public interface ICultoQueries
{
    Task<List<LocalResponse>> LocaisAsync(Guid? congregacaoId, bool incluirInativos, CancellationToken ct);
    Task<List<TipoCultoResponse>> TiposAsync(bool incluirInativos, CancellationToken ct);
    Task<List<ProgramacaoResponse>> ProgramacoesAsync(Guid? congregacaoId, bool incluirInativas, CancellationToken ct);
    Task<List<CultoResumoResponse>> CultosAsync(FiltroCultos filtro, DateOnly de, DateOnly ate, CancellationToken ct);
    Task<CultoResponse?> CultoAsync(Guid id, CancellationToken ct);
    Task<List<CultoVisitanteResponse>> VisitantesAsync(Guid cultoId, CancellationToken ct);
}
