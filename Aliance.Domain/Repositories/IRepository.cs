using Aliance.Domain.Common;
using System.Linq.Expressions;

namespace Aliance.Domain.Repositories;

/// <summary>
/// Repositório de escrita de um agregado. As consultas já respeitam o tenant (filtro global),
/// então um id de outra igreja simplesmente não é encontrado. Leituras de tela/relatório
/// ficam nos serviços de consulta (Application/*Queries), com projeção direta.
/// </summary>
public interface IRepository<T> where T : EntityBase
{
    /// <summary>Carrega o agregado completo (com os filhos necessários às regras).</summary>
    Task<T?> ObterPorIdAsync(Guid id, CancellationToken ct);

    Task<List<T>> ListarAsync(Expression<Func<T, bool>> filtro, CancellationToken ct);

    Task<bool> ExisteAsync(Expression<Func<T, bool>> filtro, CancellationToken ct);

    void Adicionar(T entidade);

    void AdicionarVarios(IEnumerable<T> entidades);

    void Remover(T entidade);

    void RemoverVarios(IEnumerable<T> entidades);
}
