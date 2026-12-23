namespace Aliance.Application.Igrejas;

public interface IIgrejaQueries
{
    Task<List<IgrejaResponse>> ListarAsync(string? busca, CancellationToken ct);
    Task<IgrejaResponse?> ObterAsync(Guid id, CancellationToken ct);
    Task<List<CongregacaoResponse>> ListarCongregacoesAsync(bool incluirInativas, Guid? somente, CancellationToken ct);
}
