using Aliance.Domain.Entities.Identity;
using Aliance.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Aliance.Infrastructure.Data.Repositories;

public class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
{
    public void Adicionar(RefreshToken token) => context.RefreshTokens.Add(token);

    public Task<RefreshToken?> ObterPorHashAsync(string hash, CancellationToken ct) =>
        context.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

    public async Task RevogarTodosDoUsuarioAsync(Guid userId, CancellationToken ct)
    {
        var ativos = await context.RefreshTokens.Where(t => t.UserId == userId && t.RevogadoEm == null).ToListAsync(ct);
        foreach (var token in ativos)
            token.Revogar();
    }
}
