using Aliance.Domain.Entities.Identity;

namespace Aliance.Domain.Repositories;

public interface IRefreshTokenRepository
{
    void Adicionar(RefreshToken token);
    Task<RefreshToken?> ObterPorHashAsync(string hash, CancellationToken ct);
    Task RevogarTodosDoUsuarioAsync(Guid userId, CancellationToken ct);
}
