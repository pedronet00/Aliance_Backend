using Aliance.Application.Auth;
using Aliance.Domain.Entities.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Aliance.Infrastructure.Identity;

public static class AlianceClaims
{
    public const string UserId = "user_id";
    public const string IgrejaId = "igreja_id";
    public const string CongregacaoId = "congregacao_id";
    public const string MembroId = "membro_id";
}

public class JwtTokenService(IOptions<JwtOptions> options) : ITokenService
{
    private readonly JwtOptions _options = options.Value;

    public TimeSpan ValidadeRefreshToken => TimeSpan.FromDays(_options.RefreshTokenDias);

    public AccessToken Gerar(User user, IEnumerable<string> perfis, Guid? igrejaId)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(AlianceClaims.UserId, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Nome),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        if (igrejaId is not null) claims.Add(new Claim(AlianceClaims.IgrejaId, igrejaId.Value.ToString()));
        if (user.CongregacaoId is not null) claims.Add(new Claim(AlianceClaims.CongregacaoId, user.CongregacaoId.Value.ToString()));
        if (user.MembroId is not null) claims.Add(new Claim(AlianceClaims.MembroId, user.MembroId.Value.ToString()));
        claims.AddRange(perfis.Select(p => new Claim(ClaimTypes.Role, p)));

        var expira = DateTime.UtcNow.AddMinutes(_options.ExpiracaoMinutos);
        var credenciais = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_options.Issuer, _options.Audience, claims, DateTime.UtcNow, expira, credenciais);

        return new AccessToken(new JwtSecurityTokenHandler().WriteToken(token), expira);
    }
}
