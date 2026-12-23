using Aliance.Application.Common;
using Aliance.Application.Cultos;
using Aliance.Application.Financeiro;
using Aliance.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using static Aliance.Infrastructure.Data.Queries.QueryHelpers;

namespace Aliance.Infrastructure.Data.Queries;

public class CultoQueries(AppDbContext ctx) : ICultoQueries
{
    public Task<List<LocalResponse>> LocaisAsync(Guid? congregacaoId, bool incluirInativos, CancellationToken ct) =>
        ctx.Locais.AsNoTracking()
            .Where(l => (congregacaoId == null || l.CongregacaoId == congregacaoId) && (incluirInativos || l.Ativo))
            .OrderBy(l => l.Congregacao.Nome).ThenBy(l => l.Nome)
            .Select(l => new LocalResponse(l.Id, l.CongregacaoId, l.Congregacao.Nome, l.Nome, l.Tipo, l.Capacidade, EnderecoDto.De(l.Endereco), l.Observacoes, l.Ativo))
            .ToListAsync(ct);

    public Task<List<TipoCultoResponse>> TiposAsync(bool incluirInativos, CancellationToken ct) =>
        ctx.TiposCulto.AsNoTracking().Where(t => incluirInativos || t.Ativo).OrderBy(t => t.Nome)
            .Select(t => new TipoCultoResponse(t.Id, t.Nome, t.Cor, t.Ativo)).ToListAsync(ct);

    public async Task<List<ProgramacaoResponse>> ProgramacoesAsync(Guid? congregacaoId, bool incluirInativas, CancellationToken ct)
    {
        var lista = await ctx.ProgramacoesCulto.AsNoTracking()
            .Where(p => (congregacaoId == null || p.CongregacaoId == congregacaoId) && (incluirInativas || p.Ativa))
            .Select(p => new ProgramacaoResponse(p.Id, p.CongregacaoId, p.Congregacao.Nome, p.TipoCultoId, p.TipoCulto.Nome, p.LocalId, p.Local.Nome,
                p.DiaSemana, p.HoraInicio, p.DuracaoMinutos, p.Titulo, p.Ativa))
            .ToListAsync(ct);

        return lista.OrderBy(p => p.CongregacaoNome).ThenBy(p => p.DiaSemana).ThenBy(p => p.HoraInicio).ToList();
    }

    public async Task<List<CultoResumoResponse>> CultosAsync(FiltroCultos f, DateOnly de, DateOnly ate, CancellationToken ct)
    {
        var inicio = InicioDoDia(de);
        var fim = FimDoDia(ate);
        var q = ctx.Cultos.AsNoTracking().Where(c => c.Inicio >= inicio && c.Inicio <= fim);

        if (f.CongregacaoId is not null) q = q.Where(c => c.CongregacaoId == f.CongregacaoId);
        if (f.TipoCultoId is not null) q = q.Where(c => c.TipoCultoId == f.TipoCultoId);
        if (f.Status is not null) q = q.Where(c => c.Status == f.Status);

        return await q.OrderBy(c => c.Inicio)
            .Select(c => new CultoResumoResponse(
                c.Id, c.Inicio, c.Fim, c.Titulo, c.TipoCultoId, c.TipoCulto.Nome, c.TipoCulto.Cor, c.LocalId, c.Local.Nome,
                c.CongregacaoId, c.Congregacao.Nome, c.Status,
                c.Pregador != null ? c.Pregador.Nome : c.PregadorConvidado,
                c.PublicoAdultos == null && c.PublicoCriancas == null ? null : (c.PublicoAdultos ?? 0) + (c.PublicoCriancas ?? 0),
                ctx.Escalas.Count(e => e.CultoId == c.Id)))
            .ToListAsync(ct);
    }

    public async Task<CultoResponse?> CultoAsync(Guid id, CancellationToken ct)
    {
        var c = await ctx.Cultos.AsNoTracking()
            .Include(x => x.Congregacao).Include(x => x.TipoCulto).Include(x => x.Local)
            .Include(x => x.Pregador).Include(x => x.Dirigente)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (c is null)
            return null;

        var arrecadacao = await ctx.Contribuicoes.AsNoTracking()
            .Where(x => x.CultoId == id && x.Status == StatusContribuicao.Confirmada)
            .GroupBy(x => x.Tipo)
            .Select(g => new TotalPorChave<TipoContribuicao>(g.Key, g.Sum(x => x.Valor), g.Count()))
            .ToListAsync(ct);

        var escalas = await ctx.Escalas.AsNoTracking().Where(e => e.CultoId == id)
            .Select(e => new EscalaDoCultoResponse(e.Id, e.Ministerio.Nome, e.Status,
                e.Itens.Select(i => i.MembroId).Distinct().Count(),
                e.Itens.Where(i => i.Confirmacao == StatusConfirmacao.Confirmado).Select(i => i.MembroId).Distinct().Count(),
                e.Itens.Where(i => i.Confirmacao == StatusConfirmacao.Recusado).Select(i => i.MembroId).Distinct().Count()))
            .ToListAsync(ct);

        return new CultoResponse(
            c.Id, c.CongregacaoId, c.Congregacao.Nome, c.TipoCultoId, c.TipoCulto.Nome, c.TipoCulto.Cor, c.LocalId, c.Local.Nome,
            c.ProgramacaoCultoId, c.Titulo, c.Tema, c.TextoBase, c.Inicio, c.Fim, c.PregadorId, c.Pregador?.Nome, c.PregadorConvidado,
            c.DirigenteId, c.Dirigente?.Nome, c.Status, c.MotivoCancelamento, c.PublicoAdultos, c.PublicoCriancas, c.PublicoTotal,
            c.Decisoes, c.Observacoes, arrecadacao.Sum(a => a.Total), arrecadacao.OrderByDescending(a => a.Total).ToList(),
            await VisitantesAsync(id, ct), escalas, await RepertorioAsync(ctx, id, ct));
    }

    public Task<List<CultoVisitanteResponse>> VisitantesAsync(Guid cultoId, CancellationToken ct) =>
        ctx.CultosVisitantes.AsNoTracking().Where(v => v.CultoId == cultoId).OrderBy(v => v.Nome)
            .Select(v => new CultoVisitanteResponse(v.Id, v.Nome,
                v.Telefone == null ? null : v.Telefone.Numero,
                v.Email == null ? null : v.Email.Endereco,
                v.ComoConheceu, v.Observacao, v.MembroId))
            .ToListAsync(ct);

    internal static Task<List<MusicaDoCultoResponse>> RepertorioAsync(AppDbContext ctx, Guid cultoId, CancellationToken ct) =>
        ctx.CultosMusicas.AsNoTracking().Where(m => m.CultoId == cultoId).OrderBy(m => m.Ordem)
            .Select(m => new MusicaDoCultoResponse(m.Id, m.Ordem, m.MusicaId, m.Musica.Titulo, m.Musica.Artista, m.Tom, m.MinistranteId,
                m.Ministrante != null ? m.Ministrante.Nome : null, m.Observacao, m.Musica.Ativa))
            .ToListAsync(ct);
}
