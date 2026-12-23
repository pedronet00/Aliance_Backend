using Aliance.Application.Ministerios;
using Aliance.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Globalization;
using System.Net;

namespace Aliance.API.Controllers;

/// <summary>
/// Página aberta pelo link do e-mail da escala: o escalado confirma ou recusa sem login.
/// GET só mostra (pré-visualizadores de link não respondem por engano); a resposta é um POST de formulário.
/// </summary>
[ApiExplorerSettings(IgnoreApi = true)]
[AllowAnonymous]
[EnableRateLimiting("publico")]
[Route("escala/{token}")]
public class EscalaPublicaController(IEscalaPublicaService service) : Controller
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    [HttpGet]
    public async Task<IActionResult> Ver(string token, CancellationToken ct)
    {
        var escala = await service.ObterAsync(token, ct);
        return Pagina(escala, null);
    }

    [HttpPost("confirmar")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Confirmar(string token, CancellationToken ct)
    {
        var escala = await service.ResponderAsync(token, true, null, ct);
        return Pagina(escala, "Presença confirmada. Obrigado por servir!");
    }

    [HttpPost("recusar")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Recusar(string token, [FromForm] string? motivo, CancellationToken ct)
    {
        var escala = await service.ResponderAsync(token, false, motivo, ct);
        return Pagina(escala, "Recebemos sua resposta. O líder do ministério foi avisado na escala.");
    }

    private ContentResult Pagina(EscalaPublicaResponse? e, string? aviso)
    {
        string corpo;
        if (e is null)
        {
            corpo = "<h1>Link inválido</h1><p>Este link de escala não existe mais ou a escala foi alterada. Fale com o líder do seu ministério.</p>";
        }
        else
        {
            var status = e.Confirmacao switch
            {
                StatusConfirmacao.Confirmado => "<span class=\"tag ok\">Confirmado</span>",
                StatusConfirmacao.Recusado => "<span class=\"tag nao\">Recusado</span>",
                _ => "<span class=\"tag\">Aguardando sua resposta</span>"
            };

            var acoes = e.PodeResponder
                ? $"""
                  <form method="post" action="{Link("confirmar")}"><button class="btn primario">Confirmar presença</button></form>
                  <form method="post" action="{Link("recusar")}" class="recusa">
                    <label for="motivo">Não poderá servir? Conte o motivo (opcional)</label>
                    <textarea id="motivo" name="motivo" maxlength="500" rows="2"></textarea>
                    <button class="btn">Não poderei servir</button>
                  </form>
                  """
                : e.CultoCancelado
                    ? "<p class=\"aviso\">Este culto foi cancelado. Você não precisa comparecer.</p>"
                    : "<p class=\"suave\">Esta escala já aconteceu ou não aceita mais respostas.</p>";

            corpo = $"""
                <p class="igreja">{H(e.Igreja)}</p>
                <h1>Olá, {H(e.Nome.Split(' ')[0])}!</h1>
                {(aviso is null ? "" : $"<p class=\"aviso\">{H(aviso)}</p>")}
                <dl>
                  <dt>Ministério</dt><dd>{H(e.Ministerio)}</dd>
                  <dt>Função</dt><dd>{H(string.Join(", ", e.Funcoes))}</dd>
                  <dt>Quando</dt><dd>{H(e.Inicio.ToString("dddd, dd/MM 'às' HH:mm", PtBr))}</dd>
                  <dt>Evento</dt><dd>{H(e.Evento)}</dd>
                  {(e.Local is null ? "" : $"<dt>Local</dt><dd>{H(e.Local)}</dd>")}
                  <dt>Situação</dt><dd>{status}</dd>
                </dl>
                {acoes}
                """;
        }

        var html = $$"""
            <!DOCTYPE html>
            <html lang="pt-BR"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
            <meta name="robots" content="noindex"><title>Escala</title>
            <style>
              body{margin:0;background:#F6F3F8;font-family:system-ui,-apple-system,"Segoe UI",sans-serif;color:#231B2E}
              main{max-width:460px;margin:40px auto;background:#fff;border-radius:14px;padding:28px;box-shadow:0 1px 3px rgba(35,27,46,.08)}
              .igreja{margin:0;color:#6E6578;font-size:13px;letter-spacing:.04em;text-transform:uppercase}
              h1{font-size:22px;margin:6px 0 18px}
              dl{display:grid;grid-template-columns:auto 1fr;gap:8px 16px;margin:0 0 22px}
              dt{color:#6E6578;font-size:14px} dd{margin:0;font-weight:600}
              .tag{background:#F1EBFA;padding:2px 8px;border-radius:99px;font-size:13px}
              .ok{background:#E3F4E8;color:#1F6B3A} .nao{background:#FBE5E3;color:#A3302A}
              .aviso{background:#FFF6DD;border-radius:8px;padding:10px 12px}
              .btn{width:100%;padding:12px;border-radius:10px;border:1px solid #D9D2E0;background:#fff;font-size:15px;cursor:pointer}
              .primario{background:#2A1F3D;color:#fff;border-color:#2A1F3D;margin-bottom:18px}
              .recusa label{display:block;font-size:14px;color:#6E6578;margin-bottom:6px}
              textarea{width:100%;box-sizing:border-box;border:1px solid #D9D2E0;border-radius:8px;padding:8px;font:inherit;margin-bottom:8px}
              .suave{color:#6E6578}
            </style></head>
            <body><main>{{corpo}}</main></body></html>
            """;

        return new ContentResult { Content = html, ContentType = "text/html; charset=utf-8", StatusCode = e is null ? 404 : 200 };
    }

    private string Link(string acao) => $"{Request.PathBase}/escala/{WebUtility.UrlEncode((string)RouteData.Values["token"]!)}/{acao}";

    private static string H(string texto) => WebUtility.HtmlEncode(texto);
}
