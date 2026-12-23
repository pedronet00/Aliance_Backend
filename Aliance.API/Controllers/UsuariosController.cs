using Aliance.API.Configurations;
using Aliance.Application.Common;
using Aliance.Application.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aliance.API.Controllers;

[Route("api/v1/usuarios")]
public class UsuariosController(IUsuarioService service) : ApiControllerBase
{
    [Authorize(Policy = Policies.Administracao), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? busca, CancellationToken ct) => Responder(await service.ListarAsync(busca, ct));

    [Authorize(Policy = Policies.Administracao), HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Responder(await service.ObterAsync(id, ct));

    /// <summary>Cria o usuário e envia o convite por e-mail (ou define a senha direto, se informada).</summary>
    [Authorize(Policy = Policies.Administracao), HttpPost]
    public async Task<IActionResult> Convidar(ConvidarUsuarioRequest request, CancellationToken ct) => Criado(await service.ConvidarAsync(request, ct));

    [Authorize(Policy = Policies.Administracao), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, AtualizarUsuarioRequest request, CancellationToken ct) => Responder(await service.AtualizarAsync(id, request, ct));

    [Authorize(Policy = Policies.Administracao), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusAsync(id, request.Ativo, ct));

    [Authorize(Policy = Policies.Administracao), HttpPost("{id:guid}/reenviar-convite")]
    public async Task<IActionResult> ReenviarConvite(Guid id, CancellationToken ct) => Responder(await service.ReenviarConviteAsync(id, ct));
}
