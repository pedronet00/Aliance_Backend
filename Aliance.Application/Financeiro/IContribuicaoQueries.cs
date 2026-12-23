using Aliance.Domain.Enums;

namespace Aliance.Application.Financeiro;

public interface IContribuicaoQueries
{
    Task<ListaContribuicoesResponse> ListarAsync(FiltroContribuicoes filtro, Guid? congregacaoEscopo, CancellationToken ct);
    Task<ContribuicaoResponse?> ObterAsync(Guid id, CancellationToken ct);
    Task<ResumoFinanceiroResponse> ResumoAsync(DateOnly de, DateOnly ate, Guid? congregacaoId, CancellationToken ct);
    Task<FinanceiroMembroResponse?> FinanceiroMembroAsync(Guid membroId, int ano, CancellationToken ct);
    Task<List<RegularidadeDizimistaResponse>> RegularidadeAsync(int ano, Guid? congregacaoId, CancellationToken ct);
    Task<List<ItemInforme>> ItensInformeAsync(Guid membroId, int ano, CancellationToken ct);
}
