using Aliance.Application.Common;
using Aliance.Application.Cultos;

namespace Aliance.Application.Louvor;

public sealed record MusicaRequest(
    string Titulo, string? Artista, string? TomOriginal, int? Bpm, string? LinkVideo, string? LinkAudio, string? LinkCifra,
    string? Letra, string? Cifra, IReadOnlyList<string>? Tags);

public enum OrdenacaoMusicas { Titulo = 1, MaisTocadas = 2, HaMaisTempoSemTocar = 3 }

public sealed record FiltroMusicas : Paginacao
{
    public string? Busca { get; init; }
    public string? Tag { get; init; }
    public string? Tom { get; init; }
    public bool IncluirInativas { get; init; }
    public OrdenacaoMusicas Ordenacao { get; init; } = OrdenacaoMusicas.Titulo;
}

public sealed record MusicaResumoResponse(
    Guid Id, string Titulo, string? Artista, string? TomOriginal, int? Bpm, IReadOnlyList<string> Tags, bool Ativa, int VezesTocada, DateOnly? UltimaVez);

public sealed record ExecucaoMusicaResponse(Guid CultoId, DateTime Data, string Evento, string? Tom, string? Ministrante);

public sealed record MusicaResponse(
    Guid Id, string Titulo, string? Artista, string? TomOriginal, int? Bpm, string? LinkVideo, string? LinkAudio, string? LinkCifra,
    string? Letra, string? Cifra, IReadOnlyList<string> Tags, bool Ativa, int VezesTocada, DateOnly? UltimaVez,
    IReadOnlyList<ExecucaoMusicaResponse> UltimasExecucoes);

public sealed record RepertorioItemRequest(Guid MusicaId, string? Tom, Guid? MinistranteId, string? Observacao);
public sealed record DefinirRepertorioRequest(IReadOnlyList<RepertorioItemRequest> Musicas);

/// <param name="Alertas">Avisos não bloqueantes (ex.: música tocada há poucos dias).</param>
public sealed record RepertorioResponse(Guid CultoId, IReadOnlyList<MusicaDoCultoResponse> Musicas, IReadOnlyList<string> Alertas);

public sealed record MaisTocadaResponse(Guid MusicaId, string Titulo, string? Artista, int Vezes, DateOnly UltimaVez);

public interface ILouvorQueries
{
    Task<PagedResult<MusicaResumoResponse>> MusicasAsync(FiltroMusicas filtro, CancellationToken ct);
    Task<MusicaResponse?> MusicaAsync(Guid id, CancellationToken ct);
    Task<List<MusicaDoCultoResponse>> RepertorioAsync(Guid cultoId, CancellationToken ct);
    /// <summary>Tags em uso, em ordem alfabética.</summary>
    Task<List<string>> TagsAsync(bool incluirInativas, CancellationToken ct);
    Task<List<MaisTocadaResponse>> MaisTocadasAsync(DateOnly de, DateOnly ate, int top, CancellationToken ct);

    /// <summary>Último culto não cancelado (antes do informado) em que cada música está no repertório, já realizado ou não.</summary>
    Task<Dictionary<Guid, DateTime>> UltimasExecucoesAsync(IReadOnlyCollection<Guid> musicaIds, Guid ignorarCultoId, DateTime antesDe, CancellationToken ct);
}
