using Aliance.API.Configurations;
using Aliance.Application.Common;
using Aliance.Application.Cultos;
using Aliance.Application.Louvor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aliance.API.Controllers;

[Route("api/v1/locais")]
public class LocaisController(ICadastrosCultoService service) : ApiControllerBase
{
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] Guid? congregacaoId, [FromQuery] bool incluirInativos, CancellationToken ct) =>
        Responder(await service.ListarLocaisAsync(congregacaoId, incluirInativos, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost]
    public async Task<IActionResult> Criar(LocalRequest request, CancellationToken ct) => Criado(await service.CriarLocalAsync(request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, LocalRequest request, CancellationToken ct) => Responder(await service.AtualizarLocalAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusLocalAsync(id, request.Ativo, ct));
}

[Route("api/v1/tipos-culto")]
public class TiposCultoController(ICadastrosCultoService service) : ApiControllerBase
{
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] bool incluirInativos, CancellationToken ct) => Responder(await service.ListarTiposAsync(incluirInativos, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost]
    public async Task<IActionResult> Criar(TipoCultoRequest request, CancellationToken ct) => Criado(await service.CriarTipoAsync(request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, TipoCultoRequest request, CancellationToken ct) => Responder(await service.AtualizarTipoAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusTipoAsync(id, request.Ativo, ct));
}

[Route("api/v1/programacoes-culto")]
public class ProgramacoesCultoController(ICadastrosCultoService service) : ApiControllerBase
{
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] Guid? congregacaoId, [FromQuery] bool incluirInativas, CancellationToken ct) =>
        Responder(await service.ListarProgramacoesAsync(congregacaoId, incluirInativas, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost]
    public async Task<IActionResult> Criar(ProgramacaoRequest request, CancellationToken ct) => Criado(await service.CriarProgramacaoAsync(request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, ProgramacaoRequest request, CancellationToken ct) => Responder(await service.AtualizarProgramacaoAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusProgramacaoAsync(id, request.Ativo, ct));

    /// <summary>Gera os cultos do período a partir das programações (pula os já gerados e avisa conflitos de local).</summary>
    [Authorize(Policy = Policies.Gestao), HttpPost("gerar-cultos")]
    public async Task<IActionResult> GerarCultos(GerarCultosRequest request, CancellationToken ct) => Responder(await service.GerarCultosAsync(request, ct));
}

[Route("api/v1/cultos")]
public class CultosController(ICultoService service, ILouvorService louvor) : ApiControllerBase
{
    /// <summary>Calendário de cultos (padrão: da semana passada às próximas 4 semanas).</summary>
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroCultos filtro, CancellationToken ct) => Responder(await service.ListarAsync(filtro, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Responder(await service.ObterAsync(id, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost]
    public async Task<IActionResult> Criar(CultoRequest request, CancellationToken ct) => Criado(await service.CriarAsync(request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, CultoRequest request, CancellationToken ct) => Responder(await service.AtualizarAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("{id:guid}/responsaveis")]
    public async Task<IActionResult> DefinirResponsaveis(Guid id, ResponsaveisCultoRequest request, CancellationToken ct) => Responder(await service.DefinirResponsaveisAsync(id, request, ct));

    /// <summary>Registro pós-culto: público, decisões e observações. Marca o culto como realizado.</summary>
    [Authorize(Policy = Policies.Gestao), HttpPost("{id:guid}/realizacao")]
    public async Task<IActionResult> RegistrarRealizacao(Guid id, RealizacaoCultoRequest request, CancellationToken ct) => Responder(await service.RegistrarRealizacaoAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(Guid id, CancelarCultoRequest request, CancellationToken ct) => Responder(await service.CancelarAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost("{id:guid}/reabrir")]
    public async Task<IActionResult> Reabrir(Guid id, CancellationToken ct) => Responder(await service.ReabrirAsync(id, ct));

    [Authorize(Policy = Policies.Gestao), HttpDelete("{id:guid}")]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct) => Responder(await service.ExcluirAsync(id, ct));

    [Authorize(Policy = Policies.Gestao), HttpGet("{id:guid}/visitantes")]
    public async Task<IActionResult> Visitantes(Guid id, CancellationToken ct) => Responder(await service.ListarVisitantesAsync(id, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost("{id:guid}/visitantes")]
    public async Task<IActionResult> RegistrarVisitante(Guid id, VisitanteRequest request, CancellationToken ct) => Criado(await service.RegistrarVisitanteAsync(id, request, ct));

    /// <summary>Cria o cadastro (situação Visitante) a partir do visitante do culto.</summary>
    [Authorize(Policy = Policies.Gestao), HttpPost("{id:guid}/visitantes/{visitanteId:guid}/cadastrar")]
    public async Task<IActionResult> CadastrarVisitante(Guid id, Guid visitanteId, CadastrarVisitanteRequest request, CancellationToken ct) =>
        Responder(await service.CadastrarVisitanteAsync(id, visitanteId, request, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}/repertorio")]
    public async Task<IActionResult> Repertorio(Guid id, CancellationToken ct) => Responder(await louvor.ObterRepertorioAsync(id, ct));

    /// <summary>Substitui o repertório do culto (ordem = ordem da lista). Devolve alertas de músicas repetidas recentemente.</summary>
    [Authorize(Policy = Policies.Ministerios), HttpPut("{id:guid}/repertorio")]
    public async Task<IActionResult> DefinirRepertorio(Guid id, DefinirRepertorioRequest request, CancellationToken ct) => Responder(await louvor.DefinirRepertorioAsync(id, request, ct));
}
