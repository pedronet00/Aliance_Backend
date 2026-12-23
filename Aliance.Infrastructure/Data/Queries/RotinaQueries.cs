using Aliance.Application.Rotinas;
using Aliance.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Aliance.Infrastructure.Data.Queries;

/// <summary>Consultas das rotinas: ignoram o filtro de tenant de propósito (rodam para todas as igrejas ativas).</summary>
public class RotinaQueries(AppDbContext ctx) : IRotinaQueries
{
    public async Task<List<AniversarianteRotina>> AniversariantesSemParabensAsync(DateOnly hoje, CancellationToken ct)
    {
        // Quem nasceu em 29/02 é parabenizado em 28/02 nos anos não bissextos.
        var incluir29Fev = hoje is { Month: 2, Day: 28 } && !DateTime.IsLeapYear(hoje.Year);
        var inicioAnoUtc = new DateTime(hoje.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var igrejasAtivas = ctx.Igrejas.Where(i => i.Ativa).Select(i => i.Id);

        var lista = await ctx.Membros.IgnoreQueryFilters().AsNoTracking()
            .Where(m => m.Status == StatusMembro.Ativo && m.Email != null && m.DataNascimento != null
                && igrejasAtivas.Contains(m.IgrejaId)
                && m.DataNascimento.Value.Month == hoje.Month
                && (m.DataNascimento.Value.Day == hoje.Day || (incluir29Fev && m.DataNascimento.Value.Day == 29))
                && !ctx.EmailsEnviados.Any(e => e.Categoria == CategoriaEmail.Aniversario && e.ReferenciaId == m.Id && e.Sucesso && e.EnviadoEm >= inicioAnoUtc))
            .Select(m => new { m.IgrejaId, m.Id, m.Nome, m.Email })
            .ToListAsync(ct);

        return lista.Select(m => new AniversarianteRotina(m.IgrejaId, m.Id, m.Nome, m.Email!.Endereco)).ToList();
    }

    public async Task<List<LembreteRotina>> LembretesPendentesAsync(DateOnly data, CancellationToken ct)
    {
        var inicio = QueryHelpers.InicioDoDia(data);
        var fim = QueryHelpers.FimDoDia(data);
        var igrejasAtivas = ctx.Igrejas.Where(i => i.Ativa).Select(i => i.Id);

        var linhas = await ctx.EscalasItens.IgnoreQueryFilters().AsNoTracking()
            .Where(i => i.Escala.Status == StatusEscala.Publicada && i.Escala.Inicio >= inicio && i.Escala.Inicio <= fim
                && (i.Escala.Culto == null || i.Escala.Culto.Status != StatusCulto.Cancelado)
                && i.Confirmacao != StatusConfirmacao.Recusado && i.LembreteEnviadoEm == null
                && i.Membro.Email != null && i.Membro.Status == StatusMembro.Ativo && igrejasAtivas.Contains(i.IgrejaId))
            .Select(i => new
            {
                i.Id, i.IgrejaId, i.EscalaId, i.MembroId, i.Membro.Nome, i.Membro.Email, i.Token, i.Confirmacao,
                Ministerio = i.Escala.Ministerio.Nome, Funcao = i.FuncaoMinisterio.Nome, i.Escala.Inicio, i.Escala.Observacoes,
                Evento = i.Escala.Culto != null ? (i.Escala.Culto.Titulo ?? i.Escala.Culto.TipoCulto.Nome) : (i.Escala.Titulo ?? "Escala"),
                Local = i.Escala.Culto != null ? i.Escala.Culto.Local.Nome : null
            })
            .ToListAsync(ct);

        return linhas.GroupBy(l => new { l.EscalaId, l.MembroId }).Select(g =>
        {
            var p = g.First();
            return new LembreteRotina(p.IgrejaId, p.EscalaId, p.MembroId, p.Nome, p.Email!.Endereco, p.Ministerio,
                g.Select(x => x.Funcao).Distinct().ToList(), p.Inicio, p.Evento, p.Local, p.Observacoes,
                g.All(x => x.Confirmacao == StatusConfirmacao.Confirmado), p.Token, g.Select(x => x.Id).ToList());
        }).ToList();
    }
}
