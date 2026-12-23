namespace Aliance.Infrastructure.Emails;

public class ResendOptions
{
    public const string SectionName = "Resend";

    /// <summary>Chave da API. Em desenvolvimento, fica nos user-secrets (nunca no appsettings versionado).</summary>
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.resend.com/";

    /// <summary>Endereço remetente (domínio verificado no Resend).</summary>
    public string FromEmail { get; set; } = "contato@agnustech.com.br";

    /// <summary>Nome padrão do remetente, quando o e-mail não informa o da igreja.</summary>
    public string FromName { get; set; } = "Aliance";

    public string? ReplyTo { get; set; }
}
