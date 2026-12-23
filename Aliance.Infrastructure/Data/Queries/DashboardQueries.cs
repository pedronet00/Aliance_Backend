using Aliance.Application.Dashboard;
using Aliance.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Aliance.Infrastructure.Data.Queries;

public class DashboardQueries(AppDbContext ctx) : IDashboardQueries
{
    public async Task<MembresiaPainel> MembresiaAsync(Guid? congregacaoId, DateOnly hoje, CancellationToken ct)
    {
        var ativos = ctx.Membros.AsNoTracking().Where(m => m.Status == StatusMembro.Ativo && (congregacaoId == null || m.CongregacaoId == congregacaoId));

        var porSituacao = await ativos.GroupBy(m => m.Situacao).Select(g => new { g.Key, Total = g.Count() }).ToListAsync(ct);
        var inicioMes = new DateTime(hoje.Year, hoje.Month, 1, 3, 0, 0, DateTimeKind.Utc); // 00:00 de Brasília
        var inicioAno = new DateOnly(hoje.Year, 1, 1);

        return new MembresiaPainel(
            porSituacao.FirstOrDefault(s => s.Key == SituacaoMembro.Membro)?.Total ?? 0,
            porSituacao.FirstOrDefault(s => s.Key == SituacaoMembro.Congregado)?.Total ?? 0,
            porSituacao.FirstOrDefault(s => s.Key == SituacaoMembro.Visitante)?.Total ?? 0,
            await ativos.CountAsync(m => m.DataCriacao >= inicioMes, ct),
            await ativos.CountAsync(m => m.DataBatismo >= inicioAno, ct),
            await ativos.CountAsync(m => m.Dizimista, ct));
    }

    public async Task<List<AniversariantePainel>> AniversariantesAsync(Guid? congregacaoId, DateOnly de, DateOnly ate, CancellationToken ct)
    {
        var dias = Enumerable.Range(0, ate.DayNumber - de.DayNumber + 1).Select(de.AddDays).ToList();
        var meses = dias.Select(d => d.Month).Distinct().ToList();

        var candidatos = await ctx.Membros.AsNoTracking()
            .Where(m => m.Status == StatusMembro.Ativo && m.DataNascimento != null && meses.Contains(m.DataNascimento.Value.Month)
                && (congregacaoId == null || m.CongregacaoId == congregacaoId))
            .Select(m => new { m.Id, m.Nome, Nascimento = m.DataNascimento!.Value })
            .ToListAsync(ct);

        return candidatos
            .Select(m => new { m, Dia = dias.FirstOrDefault(d => d.Month == m.Nascimento.Month && d.Day == m.Nascimento.Day) })
            .Where(x => x.Dia != default)
            .OrderBy(x => x.Dia).ThenBy(x => x.m.Nome)
            .Select(x => new AniversariantePainel(x.m.Id, x.m.Nome, x.Dia, x.Dia.Year - x.m.Nascimento.Year))
            .ToList();
    }

    public async Task<FinanceiroPainel> FinanceiroAsync(Guid? congregacaoId, DateOnly hoje, CancellationToken ct)
    {
        var inicio = new DateOnly(hoje.Year, hoje.Month, 1);
        var inicioAnterior = inicio.AddMonths(-1);
        var fimAnterior = inicio.AddDays(-1);

        var confirmadas = ctx.Contribuicoes.AsNoTracking()
            .Where(c => c.Status == StatusContribuicao.Confirmada && (congregacaoId == null || c.CongregacaoId == congregacaoId));

        var mes = await confirmadas.Where(c => c.Data >= inicio && c.Data <= hoje)
            .GroupBy(c => c.Tipo).Select(g => new { g.Key, Total = g.Sum(c => c.Valor) }).ToListAsync(ct);
        var anterior = await confirmadas.Where(c => c.Data >= inicioAnterior && c.Data <= fimAnterior).SumAsync(c => (decimal?)c.Valor, ct) ?? 0;
        var contribuiram = await confirmadas.Where(c => c.Tipo == TipoContribuicao.Dizimo && c.Competencia == inicio && c.MembroId != null)
            .Select(c => c.MembroId).Distinct().CountAsync(ct);
        var dizimistas = await ctx.Membros.CountAsync(m => m.Dizimista && m.Status == StatusMembro.Ativo
            && (congregacaoId == null || m.CongregacaoId == congregacaoId), ct);

        var total = mes.Sum(m => m.Total);
        var dizimos = mes.FirstOrDefault(m => m.Key == TipoContribuicao.Dizimo)?.Total ?? 0;
        var ofertas = mes.Where(m => m.Key is TipoContribuicao.Oferta or TipoContribuicao.Missoes).Sum(m => m.Total);

        return new FinanceiroPainel(total, dizimos, ofertas, total - dizimos - ofertas, anterior,
            anterior == 0 ? null : Math.Round((total - anterior) * 100 / anterior, 1), contribuiram, dizimistas);
    }

    public async Task<EscalasPainel> EscalasAsync(Guid? congregacaoId, DateTime agora, CancellationToken ct)
    {
        var futuras = ctx.Escalas.AsNoTracking().Where(e => e.Inicio >= agora
            && (congregacaoId == null || (e.Culto != null ? e.Culto.CongregacaoId == congregacaoId : (e.Ministerio.CongregacaoId == null || e.Ministerio.CongregacaoId == congregacaoId))));

        var itensPublicados = futuras.Where(e => e.Status == StatusEscala.Publicada).SelectMany(e => e.Itens);

        return new EscalasPainel(
            await futuras.CountAsync(e => e.Status == StatusEscala.Rascunho, ct),
            await itensPublicados.CountAsync(i => i.Confirmacao == StatusConfirmacao.Pendente, ct),
            await itensPublicados.CountAsync(i => i.Confirmacao == StatusConfirmacao.Recusado, ct));
    }
}
