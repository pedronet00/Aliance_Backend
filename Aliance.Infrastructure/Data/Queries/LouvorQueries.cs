using Aliance.Domain.Common;
using Aliance.Application.Common;
using Aliance.Application.Cultos;
using Aliance.Application.Louvor;
using Aliance.Domain.Entities.Louvor;
using Aliance.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Aliance.Infrastructure.Data.Queries;

public class LouvorQueries(AppDbContext ctx) : ILouvorQueries
{
    /// <summary>Execuções que contam no histórico: cultos não cancelados que já começaram.</summary>
    private IQueryable<CultoMusica> Execucoes(DateTime agora) =>
        ctx.CultosMusicas.Where(cm => cm.Culto.Status != StatusCulto.Cancelado && cm.Culto.Inicio <= agora);

    public async Task<PagedResult<MusicaResumoResponse>> MusicasAsync(FiltroMusicas f, CancellationToken ct)
    {
        var agora = FusoBrasilia.Agora;
        var q = ctx.Musicas.AsNoTracking();

        if (!f.IncluirInativas) q = q.Where(m => m.Ativa);
        if (!string.IsNullOrWhiteSpace(f.Busca))
        {
            var busca = f.Busca.Trim();
            q = q.Where(m => m.Titulo.Contains(busca) || (m.Artista != null && m.Artista.Contains(busca)));
        }
        if (!string.IsNullOrWhiteSpace(f.Tag)) q = q.Where(m => m.Tags != null && m.Tags.Contains(f.Tag.Trim().ToLower()));
        if (!string.IsNullOrWhiteSpace(f.Tom)) q = q.Where(m => m.TomOriginal == f.Tom.Trim());

        var execucoes = Execucoes(agora);
        var projetada = q.Select(m => new
        {
            m.Id, m.Titulo, m.Artista, m.TomOriginal, m.Bpm, m.Tags, m.Ativa,
            Vezes = execucoes.Count(e => e.MusicaId == m.Id),
            Ultima = execucoes.Where(e => e.MusicaId == m.Id).Max(e => (DateTime?)e.Culto.Inicio)
        });

        projetada = f.Ordenacao switch
        {
            OrdenacaoMusicas.MaisTocadas => projetada.OrderByDescending(m => m.Vezes).ThenBy(m => m.Titulo),
            OrdenacaoMusicas.HaMaisTempoSemTocar => projetada.OrderBy(m => m.Ultima).ThenBy(m => m.Titulo),
            _ => projetada.OrderBy(m => m.Titulo)
        };

        var total = await q.CountAsync(ct);
        var itens = await projetada.Skip(f.Pular).Take(f.TamanhoPagina).ToListAsync(ct);

        return new PagedResult<MusicaResumoResponse>(itens.Select(m => new MusicaResumoResponse(m.Id, m.Titulo, m.Artista, m.TomOriginal, m.Bpm,
            Tags(m.Tags), m.Ativa, m.Vezes, m.Ultima is null ? null : DateOnly.FromDateTime(m.Ultima.Value))).ToList(), f.Pagina, f.TamanhoPagina, total);
    }

    public async Task<MusicaResponse?> MusicaAsync(Guid id, CancellationToken ct)
    {
        var m = await ctx.Musicas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (m is null)
            return null;

        var execucoes = Execucoes(FusoBrasilia.Agora).Where(e => e.MusicaId == id);
        var vezes = await execucoes.CountAsync(ct);
        var ultimas = await execucoes.OrderByDescending(e => e.Culto.Inicio).Take(10)
            .Select(e => new ExecucaoMusicaResponse(e.CultoId, e.Culto.Inicio, e.Culto.Titulo ?? e.Culto.TipoCulto.Nome, e.Tom,
                e.Ministrante != null ? e.Ministrante.Nome : null))
            .ToListAsync(ct);

        return new MusicaResponse(m.Id, m.Titulo, m.Artista, m.TomOriginal, m.Bpm, m.LinkVideo, m.LinkAudio, m.LinkCifra, m.Letra, m.Cifra,
            m.ListaTags, m.Ativa, vezes, ultimas.Count == 0 ? null : DateOnly.FromDateTime(ultimas[0].Data), ultimas);
    }

    public Task<List<MusicaDoCultoResponse>> RepertorioAsync(Guid cultoId, CancellationToken ct) => CultoQueries.RepertorioAsync(ctx, cultoId, ct);

    public async Task<List<string>> TagsAsync(bool incluirInativas, CancellationToken ct)
    {
        var linhas = await ctx.Musicas.AsNoTracking().Where(m => m.Tags != null && (incluirInativas || m.Ativa)).Select(m => m.Tags).ToListAsync(ct);
        return linhas.SelectMany(Tags).Distinct().Order(StringComparer.Create(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), ignoreCase: true)).ToList();
    }

    public async Task<List<MaisTocadaResponse>> MaisTocadasAsync(DateOnly de, DateOnly ate, int top, CancellationToken ct)
    {
        var inicio = QueryHelpers.InicioDoDia(de);
        var fim = QueryHelpers.FimDoDia(ate);

        var linhas = await Execucoes(FusoBrasilia.Agora)
            .Where(e => e.Culto.Inicio >= inicio && e.Culto.Inicio <= fim)
            .Select(e => new { e.MusicaId, e.Musica.Titulo, e.Musica.Artista, e.Culto.Inicio })
            .ToListAsync(ct);

        return linhas.GroupBy(l => new { l.MusicaId, l.Titulo, l.Artista })
            .Select(g => new MaisTocadaResponse(g.Key.MusicaId, g.Key.Titulo, g.Key.Artista, g.Count(), DateOnly.FromDateTime(g.Max(l => l.Inicio))))
            .OrderByDescending(m => m.Vezes).ThenBy(m => m.Titulo).Take(top).ToList();
    }

    public async Task<Dictionary<Guid, DateTime>> UltimasExecucoesAsync(IReadOnlyCollection<Guid> musicaIds, Guid ignorarCultoId, DateTime antesDe, CancellationToken ct)
    {
        var linhas = await ctx.CultosMusicas.AsNoTracking()
            .Where(cm => musicaIds.Contains(cm.MusicaId) && cm.CultoId != ignorarCultoId && cm.Culto.Status != StatusCulto.Cancelado && cm.Culto.Inicio < antesDe)
            .Select(cm => new { cm.MusicaId, cm.Culto.Inicio })
            .ToListAsync(ct);

        return linhas.GroupBy(l => l.MusicaId).ToDictionary(g => g.Key, g => g.Max(l => l.Inicio));
    }

    private static IReadOnlyList<string> Tags(string? tags) => tags?.Split(", ", StringSplitOptions.RemoveEmptyEntries) ?? [];
}
