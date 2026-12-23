namespace Aliance.Application.Emails;

/// <param name="Html">Corpo em HTML.</param>
/// <param name="Texto">Versão em texto puro (clientes sem HTML; ajuda a não cair em spam).</param>
/// <param name="NomeRemetente">Nome exibido no "De" (ex.: nome da igreja). O endereço é sempre o configurado.</param>
/// <param name="ResponderPara">Reply-to (ex.: e-mail da igreja), para a resposta não ir ao sistema.</param>
public sealed record EmailMensagem(string Para, string Assunto, string Html, string Texto, string? NomeRemetente = null, string? ResponderPara = null);

public sealed record EmailResultado(bool Sucesso, string? ProvedorId, string? Erro)
{
    public static EmailResultado Falha(string erro) => new(false, null, erro);
}

/// <summary>Provedor de envio (Resend). Nunca lança exceção: devolve falha (já logada).</summary>
public interface IEmailSender
{
    Task<EmailResultado> EnviarAsync(EmailMensagem mensagem, CancellationToken ct);

    /// <summary>Envio em lote (até 100 por chamada ao provedor; listas maiores são fatiadas).</summary>
    Task<IReadOnlyList<EmailResultado>> EnviarLoteAsync(IReadOnlyList<EmailMensagem> mensagens, CancellationToken ct);
}
