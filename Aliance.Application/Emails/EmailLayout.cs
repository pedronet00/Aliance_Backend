using System.Net;
using System.Text;

namespace Aliance.Application.Emails;

/// <summary>Identidade da igreja no e-mail: nome (e logo, se houver) no cabeçalho, contato no rodapé.</summary>
public sealed record EmailMarca(string NomeIgreja, string? LogoUrl = null, string? EmailContato = null)
{
    public static readonly EmailMarca Sistema = new("Aliance");
}

/// <summary>Logos do Aliance embutidas nos e-mails (referenciadas no HTML como "cid:nome").</summary>
public static class EmailLogos
{
    public const string Cabecalho = "logo-cabecalho";
    public const string Rodape = "logo-rodape";
}

/// <summary>
/// Moldura comum dos e-mails (mesma técnica do OdonTech): tabelas e estilos inline, porque Gmail/Outlook
/// ignoram boa parte do CSS; versão em texto puro sempre junto. Paleta própria do Aliance: berinjela e dourado.
/// </summary>
internal static class EmailLayout
{
    public const string Paper = "#F6F4F1";
    public const string Deep = "#2A1F3D";
    public const string OnDeepMuted = "#C9BEDB";
    public const string Surface = "#FFFFFF";
    public const string Ink = "#231B2E";
    public const string InkSoft = "#463D52";
    public const string Muted = "#6E6578";
    public const string Line = "#E4DFE8";
    public const string Brand = "#6A3FB5";
    public const string BrandWash = "#F1EBFA";
    public const string Gold = "#9A6B12";
    public const string GoldWash = "#F7EFDC";
    public const string Green = "#1E7A52";
    public const string GreenWash = "#DFF2E8";
    public const string Red = "#A3302A";
    public const string RedWash = "#FBE5E3";

    public const string Fonte = "-apple-system, 'Segoe UI', Helvetica, Arial, sans-serif";

    public static string H(string? texto) => WebUtility.HtmlEncode(texto ?? string.Empty);

    /// <param name="preheader">Texto exibido ao lado do assunto na caixa de entrada.</param>
    /// <param name="conteudo">HTML do corpo (valores já escapados).</param>
    public static string Montar(EmailMarca marca, string titulo, string preheader, string conteudo)
    {
        var ano = DateTime.UtcNow.Year;

        // E-mails do próprio Aliance levam a logo no topo; os das igrejas têm a marca da igreja no topo e a logo no rodapé.
        var doSistema = marca == EmailMarca.Sistema;
        var assinatura = doSistema
            ? $"Enviado pelo Aliance · © {ano}"
            : $"""Enviado pelo<br><img src="cid:{EmailLogos.Rodape}" width="108" height="20" alt="Aliance" style="display:inline-block;border:0;margin-top:6px;font-weight:700;color:{Muted};">""";

        var cabecalho = doSistema
            ? $"""<img src="cid:{EmailLogos.Cabecalho}" width="194" height="36" alt="Aliance" style="display:block;border:0;outline:none;font-family:{Fonte};font-size:22px;font-weight:700;color:#FFFFFF;">"""
            : string.IsNullOrWhiteSpace(marca.LogoUrl)
            ? $"""<span style="font-family:{Fonte};font-size:22px;font-weight:700;color:#FFFFFF;letter-spacing:-0.2px;">{H(marca.NomeIgreja)}</span>"""
            : $"""<img src="{H(marca.LogoUrl)}" height="48" alt="{H(marca.NomeIgreja)}" style="display:block;border:0;outline:none;height:48px;max-width:260px;font-family:{Fonte};font-size:20px;color:#FFFFFF;">""";

        var contato = string.IsNullOrWhiteSpace(marca.EmailContato)
            ? ""
            : $"""Fale com a igreja: <a href="mailto:{H(marca.EmailContato)}" style="color:{Brand};text-decoration:none;font-weight:600;">{H(marca.EmailContato)}</a><br>""";

        return $$"""
        <!DOCTYPE html>
        <html lang="pt-BR" xmlns="http://www.w3.org/1999/xhtml">
        <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <meta name="x-apple-disable-message-reformatting">
        <meta name="color-scheme" content="light">
        <meta name="supported-color-schemes" content="light">
        <title>{{H(titulo)}}</title>
        <style>
          body { margin:0; padding:0; }
          a { color:{{Brand}}; }
          @media (max-width:600px) {
            .card-pad { padding:28px 22px !important; }
            .h1 { font-size:22px !important; }
          }
        </style>
        </head>
        <body style="margin:0;padding:0;background:{{Paper}};-webkit-font-smoothing:antialiased;">
        <div style="display:none;max-height:0;overflow:hidden;opacity:0;mso-hide:all;">{{H(preheader)}}&#847;&zwnj;&nbsp;&#847;&zwnj;&nbsp;&#847;&zwnj;&nbsp;&#847;&zwnj;&nbsp;</div>
        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background:{{Paper}};">
          <tr>
            <td align="center" style="padding:32px 16px;">
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width:560px;">
                <tr>
                  <td style="background:{{Deep}};border-radius:14px 14px 0 0;padding:24px 36px;">
                    {{cabecalho}}
                  </td>
                </tr>
                <tr>
                  <td class="card-pad" style="background:{{Surface}};border:1px solid {{Line}};border-top:0;border-radius:0 0 14px 14px;padding:36px 36px 32px;font-family:{{Fonte}};font-size:16px;line-height:1.6;color:{{InkSoft}};">
                    {{conteudo}}
                  </td>
                </tr>
                <tr>
                  <td style="padding:24px 12px 0;font-family:{{Fonte}};font-size:13px;line-height:1.6;color:{{Muted}};text-align:center;">
                    {{contato}}
                    Você recebeu este e-mail porque tem cadastro em {{H(marca.NomeIgreja)}}.<br>
                    {{assinatura}}
                  </td>
                </tr>
              </table>
            </td>
          </tr>
        </table>
        </body>
        </html>
        """;
    }

    public static string Titulo(string texto) =>
        $"""<h1 class="h1" style="margin:0 0 16px;font-family:{Fonte};font-size:26px;line-height:1.25;font-weight:700;color:{Ink};letter-spacing:-0.3px;">{H(texto)}</h1>""";

    /// <param name="html">Conteúdo já escapado (pode conter &lt;strong&gt;).</param>
    public static string Paragrafo(string html, string? estiloExtra = null) =>
        $"""<p style="margin:0 0 16px;{estiloExtra}">{html}</p>""";

    /// <summary>Converte texto livre (com quebras de linha) em parágrafos escapados.</summary>
    public static string TextoLivre(string texto) =>
        string.Concat(texto.Replace("\r\n", "\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(p => Paragrafo(H(p.Trim()).Replace("\n", "<br>"))));

    /// <summary>Botão "à prova de Outlook": célula de tabela com fundo, não só o link.</summary>
    public static string Botao(string texto, string url, string cor = Brand) =>
        $$"""
        <table role="presentation" cellpadding="0" cellspacing="0" border="0" style="margin:8px 0 24px;">
          <tr>
            <td align="center" bgcolor="{{cor}}" style="border-radius:10px;">
              <a href="{{H(url)}}" target="_blank" style="display:inline-block;padding:14px 26px;font-family:{{Fonte}};font-size:16px;font-weight:600;line-height:1.2;color:#FFFFFF;text-decoration:none;border-radius:10px;">{{H(texto)}}</a>
            </td>
          </tr>
        </table>
        """;

    public static string Etiqueta(string texto, string cor, string fundo) =>
        $"""<span style="display:inline-block;padding:4px 10px;border-radius:999px;background:{fundo};color:{cor};font-size:13px;font-weight:600;line-height:1.4;">{H(texto)}</span>""";

    public static string Caixa(string html, string fundo = BrandWash) =>
        $$"""
        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="margin:8px 0 24px;">
          <tr>
            <td style="background:{{fundo}};border-radius:12px;padding:18px 20px;font-family:{{Fonte}};font-size:15px;line-height:1.6;color:{{InkSoft}};">{{html}}</td>
          </tr>
        </table>
        """;

    /// <summary>Tabela rótulo/valor (detalhes de escala, recibo).</summary>
    public static string Detalhes(params (string Rotulo, string Valor)[] linhas) =>
        $$"""
        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="margin:4px 0 24px;border-top:1px solid {{Line}};">
          {{string.Concat(linhas.Select(l => $$"""
          <tr>
            <td style="padding:10px 0;border-bottom:1px solid {{Line}};font-size:14px;color:{{Muted}};width:38%;vertical-align:top;">{{H(l.Rotulo)}}</td>
            <td style="padding:10px 0;border-bottom:1px solid {{Line}};font-size:15px;color:{{Ink}};font-weight:600;vertical-align:top;">{{H(l.Valor)}}</td>
          </tr>
          """))}}
        </table>
        """;

    public static string LinkAlternativo(string url) =>
        Paragrafo(
            $"""Se o botão não funcionar, copie e cole este endereço no navegador:<br><a href="{H(url)}" style="color:{Brand};word-break:break-all;">{H(url)}</a>""",
            $"font-size:13px;color:{Muted};");

    private static readonly HashSet<string> Tratamentos = new(StringComparer.OrdinalIgnoreCase)
    {
        "pr", "pr.", "pra", "pra.", "pastor", "pastora", "ev", "ev.", "dc", "dc.", "pb", "pb.", "presb.", "irmão", "irmã", "ir.", "dr", "dr.", "dra", "dra."
    };

    /// <summary>Primeiro nome para a saudação, ignorando títulos (Pr., Ev., Dc., Ir....).</summary>
    public static string PrimeiroNome(string nome)
    {
        var partes = (nome ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return partes.FirstOrDefault(p => !Tratamentos.Contains(p)) ?? partes.FirstOrDefault() ?? string.Empty;
    }

    public static string Texto(EmailMarca marca, params string[] linhas)
    {
        var sb = new StringBuilder();
        foreach (var linha in linhas)
            sb.AppendLine(linha);
        sb.AppendLine();
        sb.AppendLine("--");
        sb.AppendLine(marca.NomeIgreja);
        if (!string.IsNullOrWhiteSpace(marca.EmailContato))
            sb.AppendLine($"Contato: {marca.EmailContato}");
        sb.AppendLine("Enviado pelo Aliance");
        return sb.ToString();
    }
}
