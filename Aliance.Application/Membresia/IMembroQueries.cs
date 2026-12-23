namespace Aliance.Application.Membresia;

public interface IMembroQueries
{
    Task<Common.PagedResult<MembroResumoResponse>> ListarAsync(FiltroMembros filtro, Guid? congregacaoEscopo, DateOnly hoje, CancellationToken ct);
    Task<MembroResponse?> ObterAsync(Guid id, DateOnly hoje, CancellationToken ct);
    Task<List<MembroHistoricoResponse>> HistoricoAsync(Guid membroId, CancellationToken ct);
    Task<List<FamiliarResponse>> FamiliaAsync(Guid membroId, DateOnly hoje, CancellationToken ct);
    Task<List<AniversarianteResponse>> AniversariantesAsync(int mes, int? dia, Guid? congregacaoId, int ano, CancellationToken ct);
    Task<List<CargoResponse>> CargosAsync(bool incluirInativos, CancellationToken ct);

    /// <summary>True se o membro tem contribuições, escalas, ministérios, EBD, família ou usuário: aí não pode ser excluído.</summary>
    Task<bool> PossuiVinculosAsync(Guid membroId, CancellationToken ct);
}
