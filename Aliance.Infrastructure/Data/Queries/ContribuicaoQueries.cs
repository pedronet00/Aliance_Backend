using Aliance.Application.Common;
using Aliance.Application.Financeiro;
using Aliance.Domain.Entities.Financeiro;
using Aliance.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Aliance.Infrastructure.Data.Queries;

public class ContribuicaoQueries(AppDbContext ctx) : IContribuicaoQueries
{
    public async Task<ListaContribuicoesResponse> ListarAsync(FiltroContribuicoes f, Guid? congregacaoEscopo, CancellationToken ct)
    {
        var q = ctx.Contribuicoes.AsNoTracking();

        if (congregacaoEscopo is not null) q = q.Where(c => c.CongregacaoId == congregacaoEscopo);
        if (f.De is not null) q = q.Where(c => c.Data >= f.De);
        if (f.Ate is not null) q = q.Where(c => c.Data <= f.Ate);
        if (f.Tipo is not null) q = q.Where(c => c.Tipo == f.Tipo);
        if (f.MembroId is not null) q = q.Where(c => c.MembroId == f.MembroId);
        if (f.FormaPagamento is not null) q = q.Where(c => c.FormaPagamento == f.FormaPagamento);
        if (f.Status is not null) q = q.Where(c => c.Status == f.Status);
        if (f.CultoId is not null) q = q.Where(c => c.CultoId == f.CultoId);

        if (!string.IsNullOrWhiteSpace(f.Busca))
        {
            var busca = f.Busca.Trim();
            q = int.TryParse(busca, out var numero)
                ? q.Where(c => c.Numero == numero)
                : q.Where(c => (c.Membro != null && c.Membro.Nome.Contains(busca)) || (c.NomeContribuinte != null && c.NomeContribuinte.Contains(busca)));
        }

        var total = await q.CountAsync(ct);
        var soma = await q.Where(c => c.Status == StatusContribuicao.Confirmada).SumAsync(c => (decimal?)c.Valor, ct) ?? 0;
        var itens = await Projetar(q.OrderByDescending(c => c.Data).ThenByDescending(c => c.Numero).Skip(f.Pular).Take(f.TamanhoPagina)).ToListAsync(ct);

        return new ListaContribuicoesResponse(new PagedResult<ContribuicaoResponse>(itens, f.Pagina, f.TamanhoPagina, total), soma);
    }

    public Task<ContribuicaoResponse?> ObterAsync(Guid id, CancellationToken ct) =>
        Projetar(ctx.Contribuicoes.AsNoTracking().Where(c => c.Id == id)).FirstOrDefaultAsync(ct);

    private static IQueryable<ContribuicaoResponse> Projetar(IQueryable<Contribuicao> q) =>
        q.Select(c => new ContribuicaoResponse(
            c.Id, c.Numero, c.CongregacaoId, c.Congregacao.Nome, c.MembroId,
            c.Membro != null ? c.Membro.Nome : null,
            c.NomeContribuinte,
            c.MembroId == null && c.NomeContribuinte == null,
            c.Tipo, c.Valor, c.Data, c.Competencia, c.FormaPagamento, c.CultoId,
            c.Culto != null ? (c.Culto.Titulo ?? c.Culto.TipoCulto.Nome) + " · " + c.Culto.Inicio.ToString("dd/MM/yyyy HH:mm") : null,
            c.Descricao, c.Status, c.EstornadaEm, c.MotivoEstorno, c.DataCriacao));

    public async Task<ResumoFinanceiroResponse> ResumoAsync(DateOnly de, DateOnly ate, Guid? congregacaoId, CancellationToken ct)
    {
        var periodo = ctx.Contribuicoes.AsNoTracking().Where(c => c.Data >= de && c.Data <= ate);
        if (congregacaoId is not null) periodo = periodo.Where(c => c.CongregacaoId == congregacaoId);

        var confirmadas = periodo.Where(c => c.Status == StatusContribuicao.Confirmada);

        var porTipo = await confirmadas.GroupBy(c => c.Tipo)
            .Select(g => new TotalPorChave<TipoContribuicao>(g.Key, g.Sum(c => c.Valor), g.Count())).ToListAsync(ct);
        var porForma = await confirmadas.GroupBy(c => c.FormaPagamento)
            .Select(g => new TotalPorChave<FormaPagamento>(g.Key, g.Sum(c => c.Valor), g.Count())).ToListAsync(ct);
        var porCongregacao = await confirmadas.GroupBy(c => c.Congregacao.Nome)
            .Select(g => new TotalPorChave<string>(g.Key, g.Sum(c => c.Valor), g.Count())).ToListAsync(ct);

        var estornado = await periodo.Where(c => c.Status == StatusContribuicao.Estornada).SumAsync(c => (decimal?)c.Valor, ct) ?? 0;
        var dizimistas = await confirmadas.Where(c => c.Tipo == TipoContribuicao.Dizimo && c.MembroId != null)
            .Select(c => c.MembroId).Distinct().CountAsync(ct);

        var totalDizimo = porTipo.FirstOrDefault(t => t.Chave == TipoContribuicao.Dizimo)?.Total ?? 0;

        return new ResumoFinanceiroResponse(de, ate, porTipo.Sum(t => t.Total), porTipo.Sum(t => t.Quantidade), estornado, dizimistas,
            dizimistas == 0 ? 0 : Math.Round(totalDizimo / dizimistas, 2),
            porTipo.OrderByDescending(t => t.Total).ToList(),
            porForma.OrderByDescending(t => t.Total).ToList(),
            porCongregacao.OrderByDescending(t => t.Total).ToList());
    }

    public async Task<FinanceiroMembroResponse?> FinanceiroMembroAsync(Guid membroId, int ano, CancellationToken ct)
    {
        var membro = await ctx.Membros.AsNoTracking().Where(m => m.Id == membroId)
            .Select(m => new { m.Nome, m.Dizimista, m.ValorReferenciaDizimo }).FirstOrDefaultAsync(ct);

        if (membro is null)
            return null;

        var inicio = new DateOnly(ano, 1, 1);
        var fim = new DateOnly(ano, 12, 31);
        var doMembro = ctx.Contribuicoes.AsNoTracking().Where(c => c.MembroId == membroId && c.Status == StatusContribuicao.Confirmada);

        // Do ano: pela data (ofertas) ou pela competência (dízimo de dezembro pago em janeiro conta em dezembro).
        var doAno = await doMembro
            .Where(c => (c.Data >= inicio && c.Data <= fim) || (c.Competencia >= inicio && c.Competencia <= fim))
            .Select(c => new { c.Tipo, c.Valor, c.Data, c.Competencia })
            .ToListAsync(ct);

        var meses = Enumerable.Range(1, 12).Select(mes =>
        {
            var dizimo = doAno.Where(c => c.Tipo == TipoContribuicao.Dizimo && c.Competencia is { } comp && comp.Year == ano && comp.Month == mes).Sum(c => c.Valor);
            var ofertas = doAno.Where(c => c.Tipo != TipoContribuicao.Dizimo && c.Data.Year == ano && c.Data.Month == mes).Sum(c => c.Valor);
            return new MesFinanceiroMembro(mes, dizimo, ofertas, dizimo + ofertas, dizimo > 0);
        }).ToList();

        var noAno = doAno.Where(c => c.Tipo == TipoContribuicao.Dizimo ? c.Competencia?.Year == ano : c.Data.Year == ano).ToList();
        var porTipo = noAno.GroupBy(c => c.Tipo).Select(g => new TotalPorChave<TipoContribuicao>(g.Key, g.Sum(c => c.Valor), g.Count()))
            .OrderByDescending(t => t.Total).ToList();

        var totalHistorico = await doMembro.SumAsync(c => (decimal?)c.Valor, ct) ?? 0;
        var primeira = await doMembro.MinAsync(c => (DateOnly?)c.Data, ct);
        var ultima = await doMembro.OrderByDescending(c => c.Data).ThenByDescending(c => c.Numero)
            .Select(c => new UltimaContribuicaoResponse(c.Data, c.Tipo, c.Valor)).FirstOrDefaultAsync(ct);
        var anos = await doMembro.Select(c => c.Data.Year).Distinct().OrderByDescending(a => a).ToListAsync(ct);

        return new FinanceiroMembroResponse(membroId, membro.Nome, membro.Dizimista, membro.ValorReferenciaDizimo, ano,
            noAno.Sum(c => c.Valor), porTipo, meses, meses.Count(m => m.DizimoEntregue), totalHistorico, primeira, ultima, anos);
    }

    public async Task<List<RegularidadeDizimistaResponse>> RegularidadeAsync(int ano, Guid? congregacaoId, CancellationToken ct)
    {
        var inicio = new DateOnly(ano, 1, 1);
        var fim = new DateOnly(ano, 12, 31);

        var dizimos = ctx.Contribuicoes.AsNoTracking()
            .Where(c => c.Tipo == TipoContribuicao.Dizimo && c.Status == StatusContribuicao.Confirmada && c.MembroId != null
                && c.Competencia >= inicio && c.Competencia <= fim);

        var membros = ctx.Membros.AsNoTracking()
            .Where(m => (m.Dizimista && m.Status == StatusMembro.Ativo) || dizimos.Any(c => c.MembroId == m.Id));
        if (congregacaoId is not null) membros = membros.Where(m => m.CongregacaoId == congregacaoId);

        var lista = await membros.Select(m => new { m.Id, m.Nome, Congregacao = m.Congregacao.Nome, m.ValorReferenciaDizimo }).ToListAsync(ct);
        var ids = lista.Select(m => m.Id).ToList();
        var entregas = await dizimos.Where(c => ids.Contains(c.MembroId!.Value))
            .Select(c => new { MembroId = c.MembroId!.Value, Competencia = c.Competencia!.Value, c.Valor }).ToListAsync(ct);

        return lista.Select(m =>
        {
            var doMembro = entregas.Where(e => e.MembroId == m.Id).ToList();
            return new RegularidadeDizimistaResponse(m.Id, m.Nome, m.Congregacao, m.ValorReferenciaDizimo,
                doMembro.Select(e => e.Competencia.Month).Distinct().Order().ToList(),
                doMembro.Sum(e => e.Valor),
                doMembro.Count == 0 ? null : doMembro.Max(e => e.Competencia));
        }).OrderBy(r => r.Nome).ToList();
    }

    public Task<List<ItemInforme>> ItensInformeAsync(Guid membroId, int ano, CancellationToken ct)
    {
        var inicio = new DateOnly(ano, 1, 1);
        var fim = new DateOnly(ano, 12, 31);

        return ctx.Contribuicoes.AsNoTracking()
            .Where(c => c.MembroId == membroId && c.Status == StatusContribuicao.Confirmada && c.Data >= inicio && c.Data <= fim)
            .OrderBy(c => c.Data).ThenBy(c => c.Numero)
            .Select(c => new ItemInforme(c.Data, c.Numero, c.Tipo, c.Competencia, c.FormaPagamento, c.Valor))
            .ToListAsync(ct);
    }
}
