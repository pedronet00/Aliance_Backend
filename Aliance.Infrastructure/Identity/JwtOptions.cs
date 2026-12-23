namespace Aliance.Infrastructure.Identity;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "Aliance";
    public string Audience { get; set; } = "Aliance";
    public int ExpiracaoMinutos { get; set; } = 60;
    public int RefreshTokenDias { get; set; } = 14;
}
