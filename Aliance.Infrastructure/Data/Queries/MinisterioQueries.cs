using Aliance.Application.Common;
using Aliance.Application.Ministerios;
using Aliance.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using static Aliance.Infrastructure.Data.Queries.QueryHelpers;

namespace Aliance.Infrastructure.Data.Queries;

public class MinisterioQueries(AppDbContext ctx) : IMinisterioQueries
{
    public Task<List<MinisterioResumoResponse>> MinisteriosAsync(Guid? congregacaoId, bool incluirInativos, CancellationToken ct) =>
        ctx.Ministerios.AsNoTracking()
            .Where(m => (congregacaoId == null || m.CongregacaoId == null || m.CongregacaoId == congregacaoId) && (incluirInativos || m.Ativo))
            .OrderBy(m => m.Nome)
            .Select(m => new MinisterioResumoResponse(m.Id, m.Nome, m.CongregacaoId, m.Congregacao != null ? m.Congregacao.Nome : null, m.EhLouvor, m.Ativo,
                m.Integrantes.Count(i => i.Ativo),
                m.Integrantes.Where(i => i.Ativo && i.EhLider).Select(i => i.Membro.Nome).ToList()))
            .ToListAsync(ct);

    public async Task<MinisterioResponse?> MinisterioAsync(Guid id, CancellationToken ct)
    {
        var m = await ctx.Ministerios.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id, x.Nome, x.Descricao, x.CongregacaoId, Congregacao = x.Congregacao != null ? x.Congregacao.Nome : null, x.EhLouvor, x.Ativo,
                Funcoes = x.Funcoes.Where(f => f.Ativa).OrderBy(f => f.Nome).Select(f => new ItemDto(f.Id, f.Nome)).ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (m is null)
            return null;

        var integrantes = await ctx.MinisteriosIntegrantes.AsNoTracking().Where(i => i.MinisterioId == id && i.Ativo)
            .Select(i => new
            {
                i.Id, i.MembroId, i.Membro.Nome, i.Membro.Telefone, i.Membro.Email, i.EhLider, i.DataEntrada,
                Funcoes = i.Funcoes.Select(f => new ItemDto(f.Id, f.Nome)).ToList()
            })
            .ToListAsync(ct);

        return new MinisterioResponse(m.Id, m.Nome, m.Descricao, m.CongregacaoId, m.Congregacao, m.EhLouvor, m.Ativo, m.Funcoes,
            integrantes.OrderByDescending(i => i.EhLider).ThenBy(i => i.Nome)
                .Select(i => new IntegranteResponse(i.Id, i.MembroId, i.Nome, i.Telefone?.Numero, i.Email?.Endereco, i.EhLider,
                    i.Funcoes.OrderBy(f => f.Nome).ToList(), i.DataEntrada))
                .ToList());
    }

    public Task<List<IndisponibilidadeResponse>> IndisponibilidadesAsync(Guid membroId, DateOnly desde, CancellationToken ct) =>
        ctx.Indisponibilidades.AsNoTracking().Where(i => i.MembroId == membroId && i.Fim >= desde).OrderBy(i => i.Inicio)
            .Select(i => new IndisponibilidadeResponse(i.Id, i.MembroId, i.Inicio, i.Fim, i.Motivo))
            .ToListAsync(ct);

    public Task<List<EscalaResumoResponse>> EscalasAsync(FiltroEscalas f, DateOnly de, DateOnly ate, Guid? congregacaoId, CancellationToken ct)
    {
        var inicio = InicioDoDia(de);
        var fim = FimDoDia(ate);
        var q = ctx.Escalas.AsNoTracking().Where(e => e.Inicio >= inicio && e.Inicio <= fim);

        if (f.MinisterioId is not null) q = q.Where(e => e.MinisterioId == f.MinisterioId);
        if (f.CultoId is not null) q = q.Where(e => e.CultoId == f.CultoId);
        if (f.Status is not null) q = q.Where(e => e.Status == f.Status);
        if (congregacaoId is not null)
            q = q.Where(e => (e.Culto != null && e.Culto.CongregacaoId == congregacaoId)
                || (e.Culto == null && (e.Ministerio.CongregacaoId == null || e.Ministerio.CongregacaoId == congregacaoId)));

        return q.OrderBy(e => e.Inicio).ThenBy(e => e.Ministerio.Nome)
            .Select(e => new EscalaResumoResponse(
                e.Id, e.MinisterioId, e.Ministerio.Nome, e.CultoId, e.Culto != null ? e.Culto.Status : null,
                e.Culto != null ? (e.Culto.Titulo ?? e.Culto.TipoCulto.Nome) : (e.Titulo ?? "Escala"),
                e.Inicio, e.Status,
                e.Itens.Select(i => i.MembroId).Distinct().Count(),
                e.Itens.Where(i => i.Confirmacao == StatusConfirmacao.Confirmado).Select(i => i.MembroId).Distinct().Count(),
                e.Itens.Where(i => i.Confirmacao == StatusConfirmacao.Recusado).Select(i => i.MembroId).Distinct().Count(),
                e.Itens.Where(i => i.Confirmacao == StatusConfirmacao.Pendente).Select(i => i.MembroId).Distinct().Count()))
            .ToListAsync(ct);
    }

    public async Task<EscalaResponse?> EscalaAsync(Guid id, CancellationToken ct)
    {
        var e = await ctx.Escalas.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id, x.MinisterioId, Ministerio = x.Ministerio.Nome, x.Ministerio.EhLouvor, x.CultoId,
                CongregacaoId = x.Culto != null ? x.Culto.CongregacaoId : x.Ministerio.CongregacaoId,
                CultoStatus = x.Culto != null ? (StatusCulto?)x.Culto.Status : null,
                Evento = x.Culto != null ? (x.Culto.Titulo ?? x.Culto.TipoCulto.Nome) : (x.Titulo ?? "Escala"),
                Local = x.Culto != null ? x.Culto.Local.Nome : null,
                x.Inicio, x.Titulo, x.Observacoes, x.Status, x.PublicadaEm,
                Itens = x.Itens.OrderBy(i => i.FuncaoMinisterio.Nome).ThenBy(i => i.Membro.Nome)
                    .Select(i => new EscalaItemResponse(i.Id, i.MembroId, i.Membro.Nome, i.FuncaoMinisterioId, i.FuncaoMinisterio.Nome,
                        i.Confirmacao, i.RespondidoEm, i.MotivoRecusa, i.NotificadoEm, i.Membro.Email != null))
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        return e is null ? null : new EscalaResponse(e.Id, e.MinisterioId, e.Ministerio, e.EhLouvor, e.CongregacaoId, e.CultoId, e.CultoStatus, e.Evento, e.Local, e.Inicio,
            e.Titulo, e.Observacoes, e.Status, e.PublicadaEm, e.Itens);
    }

    public Task<List<EscalaDoMembroResponse>> EscalasDoMembroAsync(Guid membroId, DateOnly de, DateOnly ate, Guid? congregacaoId, CancellationToken ct)
    {
        var inicio = InicioDoDia(de);
        var fim = FimDoDia(ate);

        return ctx.EscalasItens.AsNoTracking()
            .Where(i => i.MembroId == membroId && i.Escala.Inicio >= inicio && i.Escala.Inicio <= fim
                && (congregacaoId == null
                    || (i.Escala.Culto != null && i.Escala.Culto.CongregacaoId == congregacaoId)
                    || (i.Escala.Culto == null && (i.Escala.Ministerio.CongregacaoId == null || i.Escala.Ministerio.CongregacaoId == congregacaoId))))
            .OrderBy(i => i.Escala.Inicio).ThenBy(i => i.Escala.Ministerio.Nome).ThenBy(i => i.FuncaoMinisterio.Nome)
            .Select(i => new EscalaDoMembroResponse(i.EscalaId, i.Id, i.Escala.MinisterioId, i.Escala.Ministerio.Nome, i.FuncaoMinisterio.Nome,
                i.Escala.Inicio, i.Escala.CultoId, i.Escala.Culto != null ? i.Escala.Culto.Status : null,
                i.Escala.Culto != null ? (i.Escala.Culto.Titulo ?? i.Escala.Culto.TipoCulto.Nome) : (i.Escala.Titulo ?? "Escala"),
                i.Escala.Culto != null ? i.Escala.Culto.Local.Nome : null,
                i.Escala.Status, i.Confirmacao, i.RespondidoEm, i.MotivoRecusa))
            .ToListAsync(ct);
    }

    public Task<List<MinhaEscalaResponse>> MinhasEscalasAsync(Guid membroId, DateTime desde, CancellationToken ct) =>
        ctx.EscalasItens.AsNoTracking()
            .Where(i => i.MembroId == membroId && i.Escala.Status == StatusEscala.Publicada && i.Escala.Inicio >= desde)
            .OrderBy(i => i.Escala.Inicio)
            .Select(i => new MinhaEscalaResponse(i.EscalaId, i.Id, i.Escala.Ministerio.Nome, i.FuncaoMinisterio.Nome, i.Escala.Inicio,
                i.Escala.Culto != null ? (i.Escala.Culto.Titulo ?? i.Escala.Culto.TipoCulto.Nome) : (i.Escala.Titulo ?? "Escala"),
                i.Escala.Culto != null ? i.Escala.Culto.Local.Nome : null,
                i.Confirmacao, i.Escala.Culto != null ? i.Escala.Culto.Status : null))
            .ToListAsync(ct);
}
