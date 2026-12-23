using Aliance.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Aliance.API.Controllers;

[Route("api/v1/auth")]
public class AuthController(IAuthService service) : ApiControllerBase
{
    [AllowAnonymous, EnableRateLimiting("auth"), HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct) => Responder(await service.LoginAsync(request, ct));

    [AllowAnonymous, EnableRateLimiting("auth"), HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest request, CancellationToken ct) => Responder(await service.RefreshAsync(request, ct));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request, CancellationToken ct) => Responder(await service.LogoutAsync(request, ct));

    [AllowAnonymous, EnableRateLimiting("auth"), HttpPost("esqueci-senha")]
    public async Task<IActionResult> EsqueciSenha(EsqueciSenhaRequest request, CancellationToken ct) => Responder(await service.EsqueciSenhaAsync(request, ct));

    [AllowAnonymous, EnableRateLimiting("auth"), HttpPost("redefinir-senha")]
    public async Task<IActionResult> RedefinirSenha(DefinirSenhaRequest request, CancellationToken ct) => Responder(await service.RedefinirSenhaAsync(request, ct));

    /// <summary>Cria a senha a partir do link do convite.</summary>
    [AllowAnonymous, EnableRateLimiting("auth"), HttpPost("definir-senha")]
    public async Task<IActionResult> DefinirSenha(DefinirSenhaRequest request, CancellationToken ct) => Responder(await service.DefinirSenhaConviteAsync(request, ct));

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct) => Responder(await service.MeAsync(ct));

    /// <summary>Troca a senha e encerra as outras sessões. Devolve novos tokens para esta continuar.</summary>
    [HttpPut("me/senha")]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaRequest request, CancellationToken ct) => Responder(await service.AlterarSenhaAsync(request, ct));

    /// <summary>SuperAdmin: escolhe a igreja de trabalho (ou nenhuma, com igrejaId nulo). Devolve novos tokens.</summary>
    [Authorize(Policy = Configurations.Policies.SuperAdmin), HttpPost("selecionar-igreja")]
    public async Task<IActionResult> SelecionarIgreja(SelecionarIgrejaRequest request, CancellationToken ct) => Responder(await service.SelecionarIgrejaAsync(request, ct));
}
