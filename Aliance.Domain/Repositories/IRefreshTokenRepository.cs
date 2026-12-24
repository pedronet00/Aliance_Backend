using Aliance.Domain.Entities.Identity;

namespace Aliance.Domain.Repositories;

public interface IRefreshTokenRepository
{
    void Adicionar(RefreshToken token);
    Task<RefreshToken?> ObterPorHashAsync(string hash, CancellationToken ct);
    Task RevogarTodosDoUsuarioAsync(Guid userId, CancellationToken ct);

    /// <summary>Grava o último acesso direto no banco, para que dois logins simultâneos da mesma conta não entrem em conflito.</summary>
    Task RegistrarAcessoAsync(Guid userId, CancellationToken ct);
}
