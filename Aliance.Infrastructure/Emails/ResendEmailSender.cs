using Aliance.Application.Configurations;
using Aliance.Application.Emails;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Aliance.Infrastructure.Emails;

/// <summary>
/// Envio pela API HTTP do Resend (mesma abordagem do OdonTech), com suporte a lote
/// (https://resend.com/docs/api-reference/emails/send-batch-emails). Nunca lança exceção.
/// </summary>
public class ResendEmailSender(IHttpClientFactory httpClientFactory, IOptions<ResendOptions> options, IOptions<EmailOptions> emailOptions, ILogger<ResendEmailSender> logger) : IEmailSender
{
    public const string HttpClientName = "Resend";
    private const int TamanhoLote = 100;

    private readonly ResendOptions _options = options.Value;

    public async Task<EmailResultado> EnviarAsync(EmailMensagem mensagem, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            logger.LogWarning("Resend:ApiKey não configurada; e-mail \"{Assunto}\" não foi enviado.", mensagem.Assunto);
            return EmailResultado.Falha("Provedor de e-mail não configurado.");
        }

        try
        {
            var response = await Cliente().PostAsJsonAsync("emails", MontarComImagens(mensagem), ct);

            if (!response.IsSuccessStatusCode)
            {
                var corpo = await response.Content.ReadAsStringAsync(ct);
                logger.LogError("Resend recusou o e-mail \"{Assunto}\": {Status} {Corpo}", mensagem.Assunto, (int)response.StatusCode, corpo);
                return EmailResultado.Falha($"HTTP {(int)response.StatusCode}: {corpo}");
            }

            var resultado = await response.Content.ReadFromJsonAsync<ResendIdResponse>(cancellationToken: ct);
            logger.LogInformation("E-mail \"{Assunto}\" enviado pelo Resend (id {ResendId}).", mensagem.Assunto, resultado?.Id);
            return new EmailResultado(true, resultado?.Id, null);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao enviar o e-mail \"{Assunto}\" pelo Resend.", mensagem.Assunto);
            return EmailResultado.Falha(ex.Message);
        }
    }

    public async Task<IReadOnlyList<EmailResultado>> EnviarLoteAsync(IReadOnlyList<EmailMensagem> mensagens, CancellationToken ct)
    {
        if (mensagens.Count == 1)
            return [await EnviarAsync(mensagens[0], ct)];

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            logger.LogWarning("Resend:ApiKey não configurada; lote de {Quantidade} e-mail(s) não foi enviado.", mensagens.Count);
            return mensagens.Select(_ => EmailResultado.Falha("Provedor de e-mail não configurado.")).ToList();
        }

        var resultados = new List<EmailResultado>(mensagens.Count);

        foreach (var lote in mensagens.Chunk(TamanhoLote))
        {
            try
            {
                var response = await Cliente().PostAsJsonAsync("emails/batch", lote.Select(m => Montar(m, LogosAliance.SemEmbutir(m.Html, emailOptions.Value.ApiPublicUrl))).ToList(), ct);

                if (!response.IsSuccessStatusCode)
                {
                    var corpo = await response.Content.ReadAsStringAsync(ct);
                    logger.LogError("Resend recusou o lote de {Quantidade} e-mail(s): {Status} {Corpo}", lote.Length, (int)response.StatusCode, corpo);
                    resultados.AddRange(lote.Select(_ => EmailResultado.Falha($"HTTP {(int)response.StatusCode}: {corpo}")));
                    continue;
                }

                var corpoOk = await response.Content.ReadFromJsonAsync<ResendBatchResponse>(cancellationToken: ct);
                var ids = corpoOk?.Data ?? [];
                resultados.AddRange(lote.Select((_, i) => new EmailResultado(true, i < ids.Count ? ids[i].Id : null, null)));
                logger.LogInformation("Lote de {Quantidade} e-mail(s) enviado pelo Resend.", lote.Length);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao enviar lote de {Quantidade} e-mail(s) pelo Resend.", lote.Length);
                resultados.AddRange(lote.Select(_ => EmailResultado.Falha(ex.Message)));
            }
        }

        return resultados;
    }

    private HttpClient Cliente() => httpClientFactory.CreateClient(HttpClientName);

    private ResendEmailRequest MontarComImagens(EmailMensagem m)
    {
        var imagens = LogosAliance.Citadas(m.Html)
            .Select(i => new ResendAttachment($"{i.Nome}.png", Convert.ToBase64String(i.Conteudo), "image/png", i.Nome)).ToList();
        return Montar(m, m.Html) with { Attachments = imagens.Count == 0 ? null : imagens };
    }

    private ResendEmailRequest Montar(EmailMensagem m, string html)
    {
        var nome = (m.NomeRemetente ?? _options.FromName).Replace("\"", "'");
        return new ResendEmailRequest(
            From: $"\"{nome}\" <{_options.FromEmail}>",
            To: [m.Para],
            Subject: m.Assunto,
            Html: html,
            Text: m.Texto,
            ReplyTo: m.ResponderPara ?? (string.IsNullOrWhiteSpace(_options.ReplyTo) ? null : _options.ReplyTo));
    }

    private sealed record ResendEmailRequest(
        [property: JsonPropertyName("from")] string From,
        [property: JsonPropertyName("to")] string[] To,
        [property: JsonPropertyName("subject")] string Subject,
        [property: JsonPropertyName("html")] string Html,
        [property: JsonPropertyName("text")] string Text,
        [property: JsonPropertyName("reply_to"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ReplyTo,
        [property: JsonPropertyName("attachments"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<ResendAttachment>? Attachments = null);

    private sealed record ResendAttachment(
        [property: JsonPropertyName("filename")] string Filename,
        [property: JsonPropertyName("content")] string Content,
        [property: JsonPropertyName("content_type")] string ContentType,
        [property: JsonPropertyName("content_id")] string ContentId);

    private sealed record ResendIdResponse([property: JsonPropertyName("id")] string? Id);

    private sealed record ResendBatchResponse([property: JsonPropertyName("data")] List<ResendIdResponse>? Data);
}
