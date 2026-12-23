using Aliance.Application.Common;
using Aliance.Domain.Enums;

namespace Aliance.Application.Comunicacao;

public enum DestinoComunicado { TodaIgreja = 1, Congregacao = 2, Ministerio = 3, ClasseEbd = 4 }

/// <param name="DestinoId">Id da congregação, ministério ou classe (conforme o destino).</param>
public sealed record EnviarComunicadoRequest(
    string Assunto, string Mensagem, DestinoComunicado Destino, Guid? DestinoId, bool IncluirCongregados = true, bool IncluirVisitantes = false);

/// <param name="EmailsRepetidos">Pessoas que dividem o e-mail com outra e recebem numa mensagem só. Enviados + Falhas + SemEmail + EmailsRepetidos = Destinatarios.</param>
public sealed record ComunicadoResponse(int Destinatarios, int Enviados, int Falhas, int SemEmail, int EmailsRepetidos);

public sealed record PreviaComunicadoRequest(DestinoComunicado Destino, Guid? DestinoId, bool IncluirCongregados = true, bool IncluirVisitantes = false);

/// <param name="Mensagens">E-mails que serão enviados (um por endereço).</param>
public sealed record PreviaComunicadoResponse(int Destinatarios, int Mensagens, int SemEmail, int EmailsRepetidos);

public sealed record Destinatario(Guid MembroId, string Nome, string? Email);

public sealed record FiltroEmails : Paginacao
{
    public CategoriaEmail? Categoria { get; init; }
    public bool? Sucesso { get; init; }
    public DateOnly? De { get; init; }
    public DateOnly? Ate { get; init; }
    public string? Busca { get; init; }
}

public sealed record EmailEnvioResponse(Guid Id, CategoriaEmail Categoria, string Para, string Assunto, bool Sucesso, string? Erro, DateTime EnviadoEm);

public interface IComunicacaoQueries
{
    Task<List<Destinatario>> DestinatariosAsync(DestinoComunicado destino, Guid? destinoId, IReadOnlyCollection<SituacaoMembro> situacoes, Guid? congregacaoEscopo, CancellationToken ct);
    Task<PagedResult<EmailEnvioResponse>> EmailsAsync(Guid igrejaId, FiltroEmails filtro, CancellationToken ct);
}
