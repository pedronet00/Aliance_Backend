using Aliance.API.Configurations;
using Aliance.Application.Common;
using Aliance.Application.Igrejas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aliance.API.Controllers;

[Route("api/v1/igrejas")]
public class IgrejasController(IIgrejaService service) : ApiControllerBase
{
    /// <summary>SuperAdmin: cadastra a igreja com a sede e o administrador (que recebe convite por e-mail, se não informar senha).</summary>
    [Authorize(Policy = Policies.SuperAdmin), HttpPost]
    public async Task<IActionResult> Criar(CriarIgrejaRequest request, CancellationToken ct) => Criado(await service.CriarAsync(request, ct));

    [Authorize(Policy = Policies.SuperAdmin), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? busca, CancellationToken ct) => Responder(await service.ListarAsync(busca, ct));

    [Authorize(Policy = Policies.SuperAdmin), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusAsync(id, request.Ativo, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("atual")]
    public async Task<IActionResult> Atual(CancellationToken ct) => Responder(await service.ObterAtualAsync(ct));

    [Authorize(Policy = Policies.Administracao), HttpPut("atual")]
    public async Task<IActionResult> AtualizarAtual(AtualizarIgrejaRequest request, CancellationToken ct) => Responder(await service.AtualizarAtualAsync(request, ct));
}

[Route("api/v1/congregacoes")]
public class CongregacoesController(IIgrejaService service) : ApiControllerBase
{
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] bool incluirInativas, CancellationToken ct) => Responder(await service.ListarCongregacoesAsync(incluirInativas, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Responder(await service.ObterCongregacaoAsync(id, ct));

    [Authorize(Policy = Policies.Administracao), HttpPost]
    public async Task<IActionResult> Criar(CongregacaoRequest request, CancellationToken ct) => Criado(await service.CriarCongregacaoAsync(request, ct));

    [Authorize(Policy = Policies.Administracao), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, CongregacaoRequest request, CancellationToken ct) => Responder(await service.AtualizarCongregacaoAsync(id, request, ct));

    [Authorize(Policy = Policies.Administracao), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusCongregacaoAsync(id, request.Ativo, ct));

    [Authorize(Policy = Policies.Administracao), HttpPut("{id:guid}/dirigente")]
    public async Task<IActionResult> DefinirDirigente(Guid id, DefinirDirigenteRequest request, CancellationToken ct) => Responder(await service.DefinirDirigenteAsync(id, request, ct));
}
