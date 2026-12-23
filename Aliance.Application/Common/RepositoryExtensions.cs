using Aliance.Domain.Common;
using Aliance.Domain.Repositories;

namespace Aliance.Application.Common;

public static class RepositoryExtensions
{
    /// <summary>Carrega o agregado ou lança <see cref="NaoEncontradoException"/> (404).</summary>
    public static async Task<T> ObterOuFalharAsync<T>(this IRepository<T> repo, Guid id, string recurso, CancellationToken ct)
        where T : EntityBase
        => await repo.ObterPorIdAsync(id, ct) ?? throw new NaoEncontradoException(recurso);

    /// <summary>Carrega quando o id foi informado; nulo quando não.</summary>
    public static async Task<T?> ObterOpcionalAsync<T>(this IRepository<T> repo, Guid? id, string recurso, CancellationToken ct)
        where T : EntityBase
        => id is null || id == Guid.Empty ? null : await repo.ObterOuFalharAsync(id.Value, recurso, ct);
}
