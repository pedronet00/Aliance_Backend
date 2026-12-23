using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Ebd;
using Aliance.Domain.Entities.Financeiro;
using Aliance.Domain.Entities.Ministerios;
using Aliance.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Aliance.Infrastructure.Data.Repositories;

public class CultoRepository(AppDbContext context) : Repository<Culto>(context)
{
    protected override IQueryable<Culto> Agregado => Context.Cultos
        .Include(c => c.Visitantes)
        .Include(c => c.Local)
        .Include(c => c.TipoCulto);
}

public class MinisterioRepository(AppDbContext context) : Repository<Ministerio>(context)
{
    protected override IQueryable<Ministerio> Agregado => Context.Ministerios
        .Include(m => m.Funcoes)
        .Include(m => m.Integrantes).ThenInclude(i => i.Funcoes)
        .AsSplitQuery();
}

public class EscalaRepository(AppDbContext context) : Repository<Escala>(context)
{
    protected override IQueryable<Escala> Agregado => Context.Escalas.Include(e => e.Itens);
}

public class PeriodoEbdRepository(AppDbContext context) : Repository<PeriodoEbd>(context)
{
    protected override IQueryable<PeriodoEbd> Agregado => Context.PeriodosEbd.Include(p => p.Licoes);
}

public class ClasseEbdRepository(AppDbContext context) : Repository<ClasseEbd>(context)
{
    protected override IQueryable<ClasseEbd> Agregado => Context.ClassesEbd
        .Include(c => c.Professores)
        .Include(c => c.Matriculas)
        .AsSplitQuery();
}

public class AulaEbdRepository(AppDbContext context) : Repository<AulaEbd>(context)
{
    protected override IQueryable<AulaEbd> Agregado => Context.AulasEbd.Include(a => a.Presencas);
}

public class ContribuicaoRepository(AppDbContext context) : Repository<Contribuicao>(context), IContribuicaoRepository
{
    public async Task<int> ProximoNumeroAsync(Guid igrejaId, CancellationToken ct) =>
        (await Context.Contribuicoes.IgnoreQueryFilters().Where(c => c.IgrejaId == igrejaId).MaxAsync(c => (int?)c.Numero, ct) ?? 0) + 1;
}
