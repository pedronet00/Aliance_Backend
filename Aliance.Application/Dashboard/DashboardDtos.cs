using Aliance.Application.Cultos;

namespace Aliance.Application.Dashboard;

public sealed record MembresiaPainel(int Membros, int Congregados, int Visitantes, int NovosNoMes, int BatismosNoAno, int Dizimistas);

public sealed record AniversariantePainel(Guid Id, string Nome, DateOnly Data, int Idade);

/// <summary>Nulo para quem não tem acesso ao financeiro.</summary>
public sealed record FinanceiroPainel(
    decimal TotalMes, decimal Dizimos, decimal Ofertas, decimal Outros, decimal TotalMesAnterior, decimal? VariacaoPercentual,
    int DizimistasQueContribuiram, int TotalDizimistas);

public sealed record EscalasPainel(int RascunhosFuturos, int ConfirmacoesPendentes, int Recusas);

public sealed record EbdPainel(DateOnly Data, int Matriculados, int Presentes, int Visitantes, decimal PercentualPresenca, decimal Oferta);

public sealed record DashboardResponse(
    MembresiaPainel Membresia,
    IReadOnlyList<AniversariantePainel> AniversariantesDaSemana,
    FinanceiroPainel? Financeiro,
    IReadOnlyList<CultoResumoResponse> ProximosCultos,
    EscalasPainel Escalas,
    EbdPainel? Ebd);

public interface IDashboardQueries
{
    Task<MembresiaPainel> MembresiaAsync(Guid? congregacaoId, DateOnly hoje, CancellationToken ct);
    Task<List<AniversariantePainel>> AniversariantesAsync(Guid? congregacaoId, DateOnly de, DateOnly ate, CancellationToken ct);
    Task<FinanceiroPainel> FinanceiroAsync(Guid? congregacaoId, DateOnly hoje, CancellationToken ct);
    Task<EscalasPainel> EscalasAsync(Guid? congregacaoId, DateTime agora, CancellationToken ct);
}
