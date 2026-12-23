using Aliance.Application.Common;
using Aliance.Infrastructure.Identity;
using System.Security.Claims;

namespace Aliance.API.Configurations;

/// <summary>Usuário da requisição lido das claims do JWT. Fora de requisição (rotinas), é anônimo.</summary>
public class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool Autenticado => Principal?.Identity?.IsAuthenticated == true;
    public Guid? UserId => Ler(AlianceClaims.UserId);
    public string? Nome => Principal?.FindFirstValue(ClaimTypes.Name);
    public Guid? IgrejaId => Ler(AlianceClaims.IgrejaId);
    public Guid? CongregacaoId => Ler(AlianceClaims.CongregacaoId);
    public Guid? MembroId => Ler(AlianceClaims.MembroId);
    public bool EstaNoPerfil(string perfil) => Principal?.IsInRole(perfil) == true;

    private Guid? Ler(string claim) =>
        Guid.TryParse(Principal?.FindFirstValue(claim), out var id) && id != Guid.Empty ? id : null;
}
