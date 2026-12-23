using Aliance.Application.Common;
using Aliance.Domain.Enums;

namespace Aliance.Application.Cultos;

public sealed record LocalRequest(Guid? CongregacaoId, string Nome, TipoLocal Tipo, int? Capacidade, EnderecoDto? Endereco, string? Observacoes);
public sealed record LocalResponse(Guid Id, Guid CongregacaoId, string CongregacaoNome, string Nome, TipoLocal Tipo, int? Capacidade, EnderecoDto? Endereco, string? Observacoes, bool Ativo);

public sealed record TipoCultoRequest(string Nome, string? Cor);
public sealed record TipoCultoResponse(Guid Id, string Nome, string? Cor, bool Ativo);

public sealed record ProgramacaoRequest(Guid? CongregacaoId, Guid TipoCultoId, Guid LocalId, DayOfWeek DiaSemana, TimeOnly HoraInicio, int DuracaoMinutos, string? Titulo);
public sealed record ProgramacaoResponse(
    Guid Id, Guid CongregacaoId, string CongregacaoNome, Guid TipoCultoId, string TipoCulto, Guid LocalId, string Local,
    DayOfWeek DiaSemana, TimeOnly HoraInicio, int DuracaoMinutos, string? Titulo, bool Ativa);

/// <param name="ProgramacaoId">Sem programação: gera a partir de todas as programações ativas (no escopo do usuário).</param>
public sealed record GerarCultosRequest(DateOnly De, DateOnly Ate, Guid? ProgramacaoId);
public sealed record GerarCultosResponse(int Gerados, int JaExistentes, IReadOnlyList<string> Conflitos);

public sealed record CultoRequest(Guid? CongregacaoId, Guid TipoCultoId, Guid LocalId, DateTime Inicio, DateTime Fim, string? Titulo, string? Tema, string? TextoBase);
public sealed record ResponsaveisCultoRequest(Guid? PregadorId, string? PregadorConvidado, Guid? DirigenteId);
public sealed record RealizacaoCultoRequest(int? PublicoAdultos, int? PublicoCriancas, int? Decisoes, string? Observacoes);
public sealed record CancelarCultoRequest(string Motivo);
public sealed record VisitanteRequest(string Nome, string? Telefone, string? Email, string? ComoConheceu, string? Observacao);
public sealed record CadastrarVisitanteRequest(Sexo Sexo, DateOnly? DataNascimento);

public sealed record FiltroCultos
{
    public DateOnly? De { get; init; }
    public DateOnly? Ate { get; init; }
    public Guid? CongregacaoId { get; init; }
    public Guid? TipoCultoId { get; init; }
    public StatusCulto? Status { get; init; }
}

public sealed record CultoResumoResponse(
    Guid Id, DateTime Inicio, DateTime Fim, string? Titulo, Guid TipoCultoId, string TipoCulto, string? Cor,
    Guid LocalId, string Local, Guid CongregacaoId, string Congregacao, StatusCulto Status, string? Pregador, int? PublicoTotal, int Escalas);

public sealed record CultoVisitanteResponse(Guid Id, string Nome, string? Telefone, string? Email, string? ComoConheceu, string? Observacao, Guid? MembroId);

public sealed record EscalaDoCultoResponse(Guid Id, string Ministerio, StatusEscala Status, int Pessoas, int Confirmados, int Recusados);

public sealed record MusicaDoCultoResponse(Guid Id, int Ordem, Guid MusicaId, string Titulo, string? Artista, string? Tom, Guid? MinistranteId, string? Ministrante, string? Observacao, bool Ativa);

/// <param name="AvisoEscalas">Só no cancelamento: resultado dos e-mails às equipes das escalas publicadas. Nulo se não havia quem avisar.</param>
public sealed record CultoResponse(
    Guid Id,
    Guid CongregacaoId,
    string Congregacao,
    Guid TipoCultoId,
    string TipoCulto,
    string? Cor,
    Guid LocalId,
    string Local,
    Guid? ProgramacaoCultoId,
    string? Titulo,
    string? Tema,
    string? TextoBase,
    DateTime Inicio,
    DateTime Fim,
    Guid? PregadorId,
    string? PregadorNome,
    string? PregadorConvidado,
    Guid? DirigenteId,
    string? DirigenteNome,
    StatusCulto Status,
    string? MotivoCancelamento,
    int? PublicoAdultos,
    int? PublicoCriancas,
    int? PublicoTotal,
    int? Decisoes,
    string? Observacoes,
    decimal TotalArrecadado,
    IReadOnlyList<Financeiro.TotalPorChave<TipoContribuicao>> ArrecadacaoPorTipo,
    IReadOnlyList<CultoVisitanteResponse> Visitantes,
    IReadOnlyList<EscalaDoCultoResponse> Escalas,
    IReadOnlyList<MusicaDoCultoResponse> Repertorio,
    Ministerios.AvisoEscalaResponse? AvisoEscalas = null);
