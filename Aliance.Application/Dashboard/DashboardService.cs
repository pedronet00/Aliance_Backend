using Aliance.Domain.Common;
using Aliance.Application.Common;
using Aliance.Application.Cultos;
using Aliance.Application.Ebd;
using Aliance.Domain.Constants;
using Aliance.Domain.Enums;

namespace Aliance.Application.Dashboard;

public interface IDashboardService
{
    Task<Result<DashboardResponse>> ObterAsync(Guid? congregacaoId, CancellationToken ct);
}

public class DashboardService(IDashboardQueries queries, ICultoQueries cultoQueries, IEbdQueries ebdQueries, ICurrentUser currentUser) : IDashboardService
{
    public async Task<Result<DashboardResponse>> ObterAsync(Guid? congregacaoId, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var escopo = currentUser.CongregacaoEscopo(congregacaoId);
        var hoje = FusoBrasilia.Hoje;
        var agora = FusoBrasilia.Agora;

        // Consultas em sequência: o DbContext não aceita operações paralelas.
        var membresia = await queries.MembresiaAsync(escopo, hoje, ct);
        var aniversariantes = await queries.AniversariantesAsync(escopo, hoje, hoje.AddDays(6), ct);

        var veFinanceiro = currentUser.EhAdministrador() || currentUser.EstaNoPerfil(Roles.Tesouraria);
        var financeiro = veFinanceiro ? await queries.FinanceiroAsync(escopo, hoje, ct) : null;

        var cultos = (await cultoQueries.CultosAsync(new FiltroCultos { CongregacaoId = escopo, Status = StatusCulto.Agendado }, hoje, hoje.AddDays(14), ct))
            .Where(c => c.Fim >= agora).Take(5).ToList();

        var escalas = await queries.EscalasAsync(escopo, agora, ct);

        var domingo = hoje.AddDays(-(int)hoje.DayOfWeek);
        var relatorio = await ebdQueries.RelatorioDomingoAsync(domingo, escopo, ct);
        var ebd = relatorio.Classes.Any(c => c.AulaRegistrada)
            ? new EbdPainel(domingo, relatorio.Matriculados, relatorio.Presentes, relatorio.Visitantes, relatorio.PercentualPresenca, relatorio.Oferta)
            : null;

        return new DashboardResponse(membresia, aniversariantes, financeiro, cultos, escalas, ebd);
    }
}
