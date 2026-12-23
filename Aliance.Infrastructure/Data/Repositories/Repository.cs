using Aliance.Domain.Common;
using Aliance.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Aliance.Infrastructure.Data.Repositories;

/// <summary>Repositório genérico. Agregados com filhos sobrescrevem <see cref="Agregado"/> para incluí-los.</summary>
public class Repository<T>(AppDbContext context) : IRepository<T> where T : EntityBase
{
    protected readonly AppDbContext Context = context;

    /// <summary>Consulta base do agregado (com os Includes necessários às regras de domínio).</summary>
    protected virtual IQueryable<T> Agregado => Context.Set<T>();

    public Task<T?> ObterPorIdAsync(Guid id, CancellationToken ct) => Agregado.FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<List<T>> ListarAsync(Expression<Func<T, bool>> filtro, CancellationToken ct) => Agregado.Where(filtro).ToListAsync(ct);

    public Task<bool> ExisteAsync(Expression<Func<T, bool>> filtro, CancellationToken ct) => Context.Set<T>().AnyAsync(filtro, ct);

    public void Adicionar(T entidade) => Context.Set<T>().Add(entidade);

    public void AdicionarVarios(IEnumerable<T> entidades) => Context.Set<T>().AddRange(entidades);

    public void Remover(T entidade) => Context.Set<T>().Remove(entidade);

    public void RemoverVarios(IEnumerable<T> entidades) => Context.Set<T>().RemoveRange(entidades);
}
