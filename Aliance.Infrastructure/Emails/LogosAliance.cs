using Aliance.Application.Emails;
using System.Text.RegularExpressions;

namespace Aliance.Infrastructure.Emails;

/// <summary>
/// Logos do Aliance usadas nos e-mails (PNG com o fundo do layout, para não sumirem no modo escuro).
/// O HTML referencia "cid:nome"; cada forma de envio resolve a referência do seu jeito.
/// </summary>
public static partial class LogosAliance
{
    public const string Rota = "/marca";

    private static readonly Dictionary<string, byte[]> Imagens = new[] { EmailLogos.Cabecalho, EmailLogos.Rodape }.ToDictionary(n => n, Ler);

    /// <summary>Conteúdo do arquivo "nome.png", ou nulo se não existir.</summary>
    public static byte[]? Obter(string nome) => Imagens.GetValueOrDefault(nome);

    /// <summary>Imagens citadas no HTML, para irem embutidas na mensagem.</summary>
    public static IReadOnlyList<(string Nome, byte[] Conteudo)> Citadas(string html) =>
        Imagens.Where(i => html.Contains($"\"cid:{i.Key}\"")).Select(i => (i.Key, i.Value)).ToList();

    /// <summary>Para o envio em lote, que não aceita imagem embutida: usa a imagem publicada pela API ou, sem endereço público, só o nome.</summary>
    public static string SemEmbutir(string html, string apiPublicUrl) =>
        Uri.TryCreate(apiPublicUrl, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
            ? TagLogo().Replace(html, m => m.Value.Replace($"cid:{m.Groups[1].Value}", $"{apiPublicUrl.TrimEnd('/')}{Rota}/{m.Groups[1].Value}.png"))
            : TagLogo().Replace(html, "<strong>Aliance</strong>");

    [GeneratedRegex("<img src=\"cid:([a-z-]+)\"[^>]*>")]
    private static partial Regex TagLogo();

    private static byte[] Ler(string nome)
    {
        using var origem = typeof(LogosAliance).Assembly.GetManifestResourceStream($"Aliance.Infrastructure.Emails.Imagens.{nome}.png")
            ?? throw new InvalidOperationException($"Logo de e-mail não encontrada: {nome}.");
        using var destino = new MemoryStream();
        origem.CopyTo(destino);
        return destino.ToArray();
    }
}
