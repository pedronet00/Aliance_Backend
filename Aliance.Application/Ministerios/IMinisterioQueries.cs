namespace Aliance.Application.Ministerios;

public interface IMinisterioQueries
{
    Task<List<MinisterioResumoResponse>> MinisteriosAsync(Guid? congregacaoId, bool incluirInativos, CancellationToken ct);
    Task<MinisterioResponse?> MinisterioAsync(Guid id, CancellationToken ct);
    Task<List<IndisponibilidadeResponse>> IndisponibilidadesAsync(Guid membroId, DateOnly desde, CancellationToken ct);

    Task<List<EscalaResumoResponse>> EscalasAsync(FiltroEscalas filtro, DateOnly de, DateOnly ate, Guid? congregacaoId, CancellationToken ct);
    Task<EscalaResponse?> EscalaAsync(Guid id, CancellationToken ct);
    Task<List<MinhaEscalaResponse>> MinhasEscalasAsync(Guid membroId, DateTime desde, CancellationToken ct);
    Task<List<EscalaDoMembroResponse>> EscalasDoMembroAsync(Guid membroId, DateOnly de, DateOnly ate, Guid? congregacaoId, CancellationToken ct);
}
