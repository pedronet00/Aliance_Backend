using Aliance.API.Configurations;
using Aliance.Application.Common;
using Aliance.Application.Ministerios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Aliance.API.Controllers;

[Route("api/v1/ministerios")]
public class MinisteriosController(IMinisterioService service) : ApiControllerBase
{
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] Guid? congregacaoId, [FromQuery] bool incluirInativos, CancellationToken ct) =>
        Responder(await service.ListarAsync(congregacaoId, incluirInativos, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Responder(await service.ObterAsync(id, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost]
    public async Task<IActionResult> Criar(MinisterioRequest request, CancellationToken ct) => Criado(await service.CriarAsync(request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, MinisterioRequest request, CancellationToken ct) => Responder(await service.AtualizarAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusAsync(id, request.Ativo, ct));

    [Authorize(Policy = Policies.Ministerios), HttpPost("{id:guid}/funcoes")]
    public async Task<IActionResult> AdicionarFuncao(Guid id, FuncaoRequest request, CancellationToken ct) => Responder(await service.AdicionarFuncaoAsync(id, request, ct));

    [Authorize(Policy = Policies.Ministerios), HttpDelete("{id:guid}/funcoes/{funcaoId:guid}")]
    public async Task<IActionResult> RemoverFuncao(Guid id, Guid funcaoId, CancellationToken ct) => Responder(await service.RemoverFuncaoAsync(id, funcaoId, ct));

    [Authorize(Policy = Policies.Ministerios), HttpPost("{id:guid}/integrantes")]
    public async Task<IActionResult> AdicionarIntegrante(Guid id, IntegranteRequest request, CancellationToken ct) => Responder(await service.AdicionarIntegranteAsync(id, request, ct));

    [Authorize(Policy = Policies.Ministerios), HttpPut("{id:guid}/integrantes/{integranteId:guid}")]
    public async Task<IActionResult> AtualizarIntegrante(Guid id, Guid integranteId, AtualizarIntegranteRequest request, CancellationToken ct) =>
        Responder(await service.AtualizarIntegranteAsync(id, integranteId, request, ct));

    [Authorize(Policy = Policies.Ministerios), HttpDelete("{id:guid}/integrantes/{integranteId:guid}")]
    public async Task<IActionResult> RemoverIntegrante(Guid id, Guid integranteId, CancellationToken ct) => Responder(await service.RemoverIntegranteAsync(id, integranteId, ct));
}

[Route("api/v1/escalas")]
public class EscalasController(IEscalaService service) : ApiControllerBase
{
    /// <summary>Escalas do período (padrão: hoje + 60 dias).</summary>
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroEscalas filtro, CancellationToken ct) => Responder(await service.ListarAsync(filtro, ct));

    /// <summary>Escalas do usuário logado (precisa estar vinculado a um membro).</summary>
    [Authorize(Policy = Policies.Igreja), HttpGet("minhas")]
    public async Task<IActionResult> Minhas(CancellationToken ct) => Responder(await service.MinhasAsync(ct));

    [Authorize(Policy = Policies.Igreja), HttpPost("minhas/{itemId:guid}/responder")]
    public async Task<IActionResult> ResponderMinha(Guid itemId, ResponderEscalaRequest request, CancellationToken ct) => Responder(await service.ResponderMinhaAsync(itemId, request, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Responder(await service.ObterAsync(id, ct));

    [Authorize(Policy = Policies.Ministerios), HttpPost]
    public async Task<IActionResult> Criar(CriarEscalaRequest request, CancellationToken ct) => Criado(await service.CriarAsync(request, ct));

    [Authorize(Policy = Policies.Ministerios), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, AtualizarEscalaRequest request, CancellationToken ct) => Responder(await service.AtualizarAsync(id, request, ct));

    [Authorize(Policy = Policies.Ministerios), HttpDelete("{id:guid}")]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct) => Responder(await service.ExcluirAsync(id, ct));

    [Authorize(Policy = Policies.Ministerios), HttpPost("{id:guid}/itens")]
    public async Task<IActionResult> AdicionarItem(Guid id, EscalaItemRequest request, CancellationToken ct) => Responder(await service.AdicionarItemAsync(id, request, ct));

    [Authorize(Policy = Policies.Ministerios), HttpDelete("{id:guid}/itens/{itemId:guid}")]
    public async Task<IActionResult> RemoverItem(Guid id, Guid itemId, CancellationToken ct) => Responder(await service.RemoverItemAsync(id, itemId, ct));

    /// <summary>Publica e envia o e-mail para cada escalado confirmar ou recusar.</summary>
    [Authorize(Policy = Policies.Ministerios), HttpPost("{id:guid}/publicar")]
    public async Task<IActionResult> Publicar(Guid id, CancellationToken ct) => Responder(await service.PublicarAsync(id, ct));

    /// <summary>Reenvia o aviso: com membroId, só para a pessoa; sem corpo, para todos que ainda não foram avisados.</summary>
    [Authorize(Policy = Policies.Ministerios), HttpPost("{id:guid}/reenviar")]
    public async Task<IActionResult> Reenviar(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ReenviarAvisoRequest? request, CancellationToken ct) =>
        Responder(await service.ReenviarAsync(id, request, ct));
}
