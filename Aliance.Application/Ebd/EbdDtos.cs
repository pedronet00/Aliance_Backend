using Aliance.Application.Common;

namespace Aliance.Application.Ebd;

public sealed record PeriodoRequest(string Titulo, string? Revista, string? Tema, DateOnly Inicio, DateOnly Fim);
public sealed record LicaoRequest(int Numero, string Titulo, DateOnly? Data, string? TextoAureo);
public sealed record LicaoResponse(Guid Id, int Numero, string Titulo, DateOnly? Data, string? TextoAureo);
public sealed record PeriodoResponse(Guid Id, string Titulo, string? Revista, string? Tema, DateOnly Inicio, DateOnly Fim, bool Atual, IReadOnlyList<LicaoResponse> Licoes);

public sealed record ClasseRequest(Guid? CongregacaoId, string Nome, int? IdadeMinima, int? IdadeMaxima, Guid? LocalId);
public sealed record DefinirProfessoresRequest(IReadOnlyList<Guid> MembroIds);

/// <param name="Data">Início da matrícula (padrão: hoje). Informe uma data passada para lançar chamadas antigas.</param>
public sealed record MatricularRequest(IReadOnlyList<Guid> MembroIds, DateOnly? Data = null);

public sealed record ClasseResumoResponse(
    Guid Id, string Nome, Guid CongregacaoId, string Congregacao, int? IdadeMinima, int? IdadeMaxima, string? Local, bool Ativa,
    IReadOnlyList<string> Professores, int Alunos);

public sealed record AlunoResponse(Guid MembroId, string Nome, int? Idade, string? Telefone, DateOnly DataMatricula);

public sealed record ClasseResponse(
    Guid Id, string Nome, Guid CongregacaoId, string Congregacao, int? IdadeMinima, int? IdadeMaxima, Guid? LocalId, string? Local, bool Ativa,
    IReadOnlyList<ItemDto> Professores, IReadOnlyList<AlunoResponse> Alunos);

public sealed record ChamadaItemRequest(Guid MembroId, bool Presente, bool TrouxeBiblia, bool TrouxeRevista);

/// <summary>Registra a aula da classe na data (ou corrige, se já existir).</summary>
public sealed record RegistrarAulaRequest(
    Guid ClasseId, DateOnly Data, Guid? LicaoId, Guid? ProfessorId, int Visitantes, decimal Oferta, string? Observacoes,
    IReadOnlyList<ChamadaItemRequest> Chamada);

public sealed record ChamadaResponse(Guid MembroId, string Nome, bool Presente, bool TrouxeBiblia, bool TrouxeRevista);

/// <param name="Matriculados">Alunos da classe na data da aula: matrículas vigentes no dia mais quem está na chamada.</param>
public sealed record AulaResponse(
    Guid Id, Guid ClasseId, string Classe, DateOnly Data, Guid? LicaoId, string? Licao, Guid? ProfessorId, string? Professor,
    int Matriculados, int Presentes, int Ausentes, int Visitantes, int Biblias, int Revistas, decimal Oferta, string? Observacoes,
    IReadOnlyList<ChamadaResponse> Chamada);

public sealed record AulaResumoResponse(Guid Id, Guid ClasseId, string Classe, DateOnly Data, string? Licao, int Presentes, int Visitantes, decimal Oferta);

public sealed record ClasseNoDomingoResponse(
    Guid ClasseId, string Classe, Guid CongregacaoId, string Congregacao, bool AulaRegistrada, int Matriculados, int Presentes, int Ausentes, int Visitantes, int Biblias, int Revistas, decimal Oferta);

public sealed record RelatorioDomingoResponse(
    DateOnly Data, IReadOnlyList<ClasseNoDomingoResponse> Classes, int Matriculados, int Presentes, int Ausentes, int Visitantes,
    int Biblias, int Revistas, decimal Oferta, decimal PercentualPresenca);

/// <param name="FaltasSeguidas">Faltas consecutivas nas aulas mais recentes (para acompanhamento pastoral).</param>
public sealed record FrequenciaAlunoResponse(Guid MembroId, string Nome, int Aulas, int Presencas, decimal Percentual, int FaltasSeguidas);

public interface IEbdQueries
{
    Task<List<PeriodoResponse>> PeriodosAsync(DateOnly hoje, CancellationToken ct);
    Task<List<ClasseResumoResponse>> ClassesAsync(Guid? congregacaoId, bool incluirInativas, CancellationToken ct);
    Task<ClasseResponse?> ClasseAsync(Guid id, DateOnly hoje, CancellationToken ct);
    Task<List<AulaResumoResponse>> AulasAsync(Guid? classeId, Guid? congregacaoId, DateOnly de, DateOnly ate, CancellationToken ct);
    Task<AulaResponse?> AulaAsync(Guid id, CancellationToken ct);
    Task<RelatorioDomingoResponse> RelatorioDomingoAsync(DateOnly data, Guid? congregacaoId, CancellationToken ct);
    Task<List<FrequenciaAlunoResponse>> FrequenciaAsync(Guid classeId, DateOnly de, DateOnly ate, CancellationToken ct);
}
