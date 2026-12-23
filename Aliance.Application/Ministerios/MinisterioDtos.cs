using Aliance.Application.Common;
using Aliance.Domain.Enums;

namespace Aliance.Application.Ministerios;

public sealed record MinisterioRequest(Guid? CongregacaoId, string Nome, string? Descricao, bool EhLouvor);
public sealed record FuncaoRequest(string Nome);
public sealed record IntegranteRequest(Guid MembroId, IReadOnlyList<Guid> FuncaoIds, bool EhLider);
public sealed record AtualizarIntegranteRequest(IReadOnlyList<Guid> FuncaoIds, bool EhLider);

public sealed record MinisterioResumoResponse(Guid Id, string Nome, Guid? CongregacaoId, string? CongregacaoNome, bool EhLouvor, bool Ativo, int Integrantes, IReadOnlyList<string> Lideres);

public sealed record IntegranteResponse(Guid Id, Guid MembroId, string Nome, string? Telefone, string? Email, bool EhLider, IReadOnlyList<ItemDto> Funcoes, DateOnly DataEntrada);

public sealed record MinisterioResponse(
    Guid Id, string Nome, string? Descricao, Guid? CongregacaoId, string? CongregacaoNome, bool EhLouvor, bool Ativo,
    IReadOnlyList<ItemDto> Funcoes, IReadOnlyList<IntegranteResponse> Integrantes);

public sealed record IndisponibilidadeRequest(DateOnly Inicio, DateOnly Fim, string? Motivo);
public sealed record IndisponibilidadeResponse(Guid Id, Guid MembroId, DateOnly Inicio, DateOnly Fim, string? Motivo);

// Escalas -------------------------------------------------------------------

public sealed record EscalaItemRequest(Guid MembroId, Guid FuncaoId);

/// <param name="CultoId">Escala de um culto (horário vem do culto). Sem culto, informe Inicio e Titulo (ex.: ensaio).</param>
public sealed record CriarEscalaRequest(Guid MinisterioId, Guid? CultoId, DateTime? Inicio, string? Titulo, string? Observacoes, IReadOnlyList<EscalaItemRequest>? Itens);

public sealed record AtualizarEscalaRequest(Guid? CultoId, DateTime? Inicio, string? Titulo, string? Observacoes);

public sealed record FiltroEscalas
{
    public DateOnly? De { get; init; }
    public DateOnly? Ate { get; init; }
    public Guid? MinisterioId { get; init; }
    public Guid? CultoId { get; init; }
    public StatusEscala? Status { get; init; }
}

public sealed record EscalaResumoResponse(
    Guid Id, Guid MinisterioId, string Ministerio, Guid? CultoId, StatusCulto? CultoStatus, string Evento, DateTime Inicio, StatusEscala Status,
    int Pessoas, int Confirmados, int Recusados, int Pendentes);

/// <param name="TemEmail">Falso: a pessoa não recebe avisos do sistema e precisa ser avisada por outro meio.</param>
/// <param name="NotificadoEm">Nulo enquanto nenhum e-mail foi aceito para a pessoa (use reenviar).</param>
public sealed record EscalaItemResponse(
    Guid Id, Guid MembroId, string Nome, Guid FuncaoId, string Funcao, StatusConfirmacao Confirmacao,
    DateTime? RespondidoEm, string? MotivoRecusa, DateTime? NotificadoEm, bool TemEmail);

/// <param name="CongregacaoId">Congregação do culto ou, sem culto, do ministério. Nulo = igreja toda.</param>
/// <param name="Aviso">Resultado dos e-mails que a própria operação disparou (inclusão, remoção, mudança de data). Nulo se nenhum.</param>
public sealed record EscalaResponse(
    Guid Id, Guid MinisterioId, string Ministerio, bool EhLouvor, Guid? CongregacaoId, Guid? CultoId, StatusCulto? CultoStatus, string Evento,
    string? Local, DateTime Inicio, string? Titulo, string? Observacoes, StatusEscala Status, DateTime? PublicadaEm,
    IReadOnlyList<EscalaItemResponse> Itens, AvisoEscalaResponse? Aviso = null);

/// <param name="SemEmail">Nomes de quem não tem e-mail cadastrado.</param>
/// <param name="Falhas">Nomes de quem tem e-mail, mas o envio falhou.</param>
public sealed record AvisoEscalaResponse(int Notificados, IReadOnlyList<string> SemEmail, int FalhasEnvio, IReadOnlyList<string> Falhas)
{
    public static readonly AvisoEscalaResponse Vazio = new(0, [], 0, []);
}

/// <param name="MembroId">Reenvia só para esta pessoa, mesmo que já avisada. Sem ele: para todos que ainda não foram avisados.</param>
public sealed record ReenviarAvisoRequest(Guid? MembroId);

public sealed record MinhaEscalaResponse(
    Guid EscalaId, Guid ItemId, string Ministerio, string Funcao, DateTime Inicio, string Evento, string? Local, StatusConfirmacao Confirmacao,
    StatusCulto? CultoStatus);

/// <summary>Participação de um membro numa escala (uma linha por função).</summary>
public sealed record EscalaDoMembroResponse(
    Guid EscalaId, Guid ItemId, Guid MinisterioId, string Ministerio, string Funcao, DateTime Inicio, Guid? CultoId, StatusCulto? CultoStatus,
    string Evento, string? Local, StatusEscala Status, StatusConfirmacao Confirmacao, DateTime? RespondidoEm, string? MotivoRecusa);

public sealed record ResponderEscalaRequest(bool Confirmar, string? Motivo);

/// <summary>Dados mostrados na página pública de confirmação (link do e-mail).</summary>
public sealed record EscalaPublicaResponse(
    string Igreja, string Nome, string Ministerio, IReadOnlyList<string> Funcoes, DateTime Inicio, string Evento, string? Local,
    StatusConfirmacao Confirmacao, bool CultoCancelado, bool PodeResponder);
