using Aliance.Domain.Common;

namespace Aliance.Domain.Entities.Louvor;

/// <summary>Música do repertório da igreja.</summary>
public class Musica : TenantEntity
{
    public string Titulo { get; private set; } = null!;
    public string? Artista { get; private set; }
    public string? TomOriginal { get; private set; }
    public int? Bpm { get; private set; }
    public string? LinkVideo { get; private set; }
    public string? LinkAudio { get; private set; }
    public string? LinkCifra { get; private set; }
    public string? Letra { get; private set; }
    public string? Cifra { get; private set; }

    /// <summary>Tags separadas por vírgula (ex.: "adoração, ceia, rápida").</summary>
    public string? Tags { get; private set; }

    public bool Ativa { get; private set; }

    private Musica() { }

    public Musica(Guid igrejaId, string titulo, string? artista, string? tomOriginal, int? bpm, string? linkVideo, string? linkAudio,
        string? linkCifra, string? letra, string? cifra, IEnumerable<string>? tags) : base(igrejaId)
    {
        Ativa = true;
        Atualizar(titulo, artista, tomOriginal, bpm, linkVideo, linkAudio, linkCifra, letra, cifra, tags);
    }

    public void Atualizar(string titulo, string? artista, string? tomOriginal, int? bpm, string? linkVideo, string? linkAudio,
        string? linkCifra, string? letra, string? cifra, IEnumerable<string>? tags)
    {
        Titulo = Guard.Obrigatorio(titulo, "Título", 200);
        Artista = Guard.Opcional(artista, "Artista", 150);
        TomOriginal = Tom.Normalizar(tomOriginal);

        if (bpm is < 20 or > 300)
            throw new DomainException("O BPM deve ficar entre 20 e 300.");

        Bpm = bpm;
        LinkVideo = Guard.Url(linkVideo, "Link do vídeo");
        LinkAudio = Guard.Url(linkAudio, "Link do áudio");
        LinkCifra = Guard.Url(linkCifra, "Link da cifra");
        Letra = Guard.Opcional(letra, "Letra", 20000);
        Cifra = Guard.OpcionalPreservandoInicio(cifra, "Cifra", 30000);

        var lista = tags?.Select(t => t.Trim().ToLowerInvariant()).Where(t => t.Length > 0).Distinct().ToList() ?? [];
        Tags = Guard.Opcional(string.Join(", ", lista), "Tags", 300);
    }

    public IReadOnlyList<string> ListaTags => Tags?.Split(", ", StringSplitOptions.RemoveEmptyEntries) ?? [];

    public void AlterarStatus(bool ativa) => Ativa = ativa;
}
