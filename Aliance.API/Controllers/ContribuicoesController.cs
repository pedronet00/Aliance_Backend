using Aliance.API.Configurations;
using Aliance.Application.Financeiro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aliance.API.Controllers;

[Route("api/v1/contribuicoes")]
public class ContribuicoesController(IContribuicaoService service) : ApiControllerBase
{
    /// <summary>Lança dízimo (vinculado ao membro), oferta, missões etc. Sem membro: avulsa (com nome) ou anônima.</summary>
    [Authorize(Policy = Policies.Financeiro), HttpPost]
    public async Task<IActionResult> Registrar(RegistrarContribuicaoRequest request, CancellationToken ct) => Criado(await service.RegistrarAsync(request, ct));

    [Authorize(Policy = Policies.Financeiro), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroContribuicoes filtro, CancellationToken ct) => Responder(await service.ListarAsync(filtro, ct));

    [Authorize(Policy = Policies.Financeiro), HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Responder(await service.ObterAsync(id, ct));

    [Authorize(Policy = Policies.Financeiro), HttpPost("{id:guid}/estornar")]
    public async Task<IActionResult> Estornar(Guid id, EstornarContribuicaoRequest request, CancellationToken ct) => Responder(await service.EstornarAsync(id, request, ct));

    [Authorize(Policy = Policies.Financeiro), HttpGet("{id:guid}/recibo")]
    public async Task<IActionResult> Recibo(Guid id, CancellationToken ct) => Arquivo(await service.ReciboPdfAsync(id, ct));

    [Authorize(Policy = Policies.Financeiro), HttpPost("{id:guid}/recibo/enviar")]
    public async Task<IActionResult> EnviarRecibo(Guid id, CancellationToken ct) => Responder(await service.EnviarReciboAsync(id, ct));

    /// <summary>Totais do período (padrão: mês atual) por tipo, forma de pagamento e congregação.</summary>
    [Authorize(Policy = Policies.Financeiro), HttpGet("resumo")]
    public async Task<IActionResult> Resumo([FromQuery] DateOnly? de, [FromQuery] DateOnly? ate, [FromQuery] Guid? congregacaoId, CancellationToken ct) =>
        Responder(await service.ResumoAsync(de, ate, congregacaoId, ct));

    /// <summary>Regularidade dos dizimistas no ano: meses (competências) com dízimo entregue.</summary>
    [Authorize(Policy = Policies.Financeiro), HttpGet("dizimistas")]
    public async Task<IActionResult> Regularidade([FromQuery] int? ano, [FromQuery] Guid? congregacaoId, CancellationToken ct) =>
        Responder(await service.RegularidadeAsync(ano, congregacaoId, ct));
}
