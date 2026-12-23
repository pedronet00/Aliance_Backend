using Aliance.Domain.Entities.Financeiro;

namespace Aliance.Domain.Repositories;

public interface IContribuicaoRepository : IRepository<Contribuicao>
{
    /// <summary>Próximo número sequencial de contribuição da igreja.</summary>
    Task<int> ProximoNumeroAsync(Guid igrejaId, CancellationToken ct);
}
