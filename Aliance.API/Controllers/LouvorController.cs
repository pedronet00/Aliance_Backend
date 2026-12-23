using Aliance.API.Configurations;
using Aliance.Application.Common;
using Aliance.Application.Louvor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aliance.API.Controllers;

[Route("api/v1/musicas")]
public class MusicasController(ILouvorService service) : ApiControllerBase
{
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroMusicas filtro, CancellationToken ct) => Responder(await service.ListarAsync(filtro, ct));

    /// <summary>Tags em uso na igreja, para seletores.</summary>
    [Authorize(Policy = Policies.Igreja), HttpGet("tags")]
    public async Task<IActionResult> Tags([FromQuery] bool incluirInativas, CancellationToken ct) => Responder(await service.TagsAsync(incluirInativas, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("mais-tocadas")]
    public async Task<IActionResult> MaisTocadas([FromQuery] DateOnly? de, [FromQuery] DateOnly? ate, [FromQuery] int? top, CancellationToken ct) =>
        Responder(await service.MaisTocadasAsync(de, ate, top, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Responder(await service.ObterAsync(id, ct));

    [Authorize(Policy = Policies.Ministerios), HttpPost]
    public async Task<IActionResult> Criar(MusicaRequest request, CancellationToken ct) => Criado(await service.CriarAsync(request, ct));

    [Authorize(Policy = Policies.Ministerios), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, MusicaRequest request, CancellationToken ct) => Responder(await service.AtualizarAsync(id, request, ct));

    [Authorize(Policy = Policies.Ministerios), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusAsync(id, request.Ativo, ct));
}
