using Aliance.API.Configurations;
using Aliance.Application.Common;
using Aliance.Application.Financeiro;
using Aliance.Application.Membresia;
using Aliance.Application.Ministerios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aliance.API.Controllers;

[Route("api/v1/membros")]
public class MembrosController(IMembroService service, IContribuicaoService financeiro, IMinisterioService ministerios, IEscalaService escalas) : ApiControllerBase
{
    /// <summary>Lista paginada com filtros. Disponível também para tesouraria e líderes (para selecionar pessoas).</summary>
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroMembros filtro, CancellationToken ct) => Responder(await service.ListarAsync(filtro, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("aniversariantes")]
    public async Task<IActionResult> Aniversariantes([FromQuery] int? mes, [FromQuery] int? dia, [FromQuery] Guid? congregacaoId, CancellationToken ct) =>
        Responder(await service.AniversariantesAsync(mes, dia, congregacaoId, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Responder(await service.ObterAsync(id, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost]
    public async Task<IActionResult> Criar(CriarMembroRequest request, CancellationToken ct) => Criado(await service.CriarAsync(request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("{id:guid}")]
    public async Task<IActionResult> AtualizarDadosPessoais(Guid id, DadosPessoaisRequest request, CancellationToken ct) => Responder(await service.AtualizarDadosPessoaisAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("{id:guid}/eclesiastico")]
    public async Task<IActionResult> AtualizarDadosEclesiasticos(Guid id, DadosEclesiasticosRequest request, CancellationToken ct) => Responder(await service.AtualizarDadosEclesiasticosAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("{id:guid}/situacao")]
    public async Task<IActionResult> AlterarSituacao(Guid id, AlterarSituacaoRequest request, CancellationToken ct) => Responder(await service.AlterarSituacaoAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusMembroRequest request, CancellationToken ct) => Responder(await service.AlterarStatusAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("{id:guid}/congregacao")]
    public async Task<IActionResult> TransferirCongregacao(Guid id, TransferirCongregacaoRequest request, CancellationToken ct) => Responder(await service.TransferirCongregacaoAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("{id:guid}/cargo")]
    public async Task<IActionResult> DefinirCargo(Guid id, DefinirCargoRequest request, CancellationToken ct) => Responder(await service.DefinirCargoAsync(id, request, ct));

    [Authorize(Policy = Policies.Igreja), HttpPatch("{id:guid}/dizimista")]
    public async Task<IActionResult> DefinirDizimista(Guid id, DefinirDizimistaRequest request, CancellationToken ct)
    {
        if (!User.IsInRole(Domain.Constants.Roles.Tesouraria) && !User.IsInRole(Domain.Constants.Roles.Secretaria)
            && !User.IsInRole(Domain.Constants.Roles.Administrador) && !User.IsInRole(Domain.Constants.Roles.SuperAdmin))
            return Forbid();

        return Responder(await service.DefinirDizimistaAsync(id, request, ct));
    }

    /// <summary>Exclui só cadastros sem histórico; com histórico, altere o status.</summary>
    [Authorize(Policy = Policies.Gestao), HttpDelete("{id:guid}")]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct) => Responder(await service.ExcluirAsync(id, ct));

    // Histórico e família -------------------------------------------------------

    [Authorize(Policy = Policies.Gestao), HttpGet("{id:guid}/historico")]
    public async Task<IActionResult> Historico(Guid id, CancellationToken ct) => Responder(await service.HistoricoAsync(id, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost("{id:guid}/historico")]
    public async Task<IActionResult> RegistrarObservacao(Guid id, RegistrarObservacaoRequest request, CancellationToken ct) => Criado(await service.RegistrarObservacaoAsync(id, request, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}/familia")]
    public async Task<IActionResult> Familia(Guid id, CancellationToken ct) => Responder(await service.FamiliaAsync(id, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost("{id:guid}/familia")]
    public async Task<IActionResult> AdicionarFamiliar(Guid id, VinculoFamiliarRequest request, CancellationToken ct) => Responder(await service.AdicionarFamiliarAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpDelete("{id:guid}/familia/{parenteId:guid}")]
    public async Task<IActionResult> RemoverFamiliar(Guid id, Guid parenteId, CancellationToken ct) => Responder(await service.RemoverFamiliarAsync(id, parenteId, ct));

    // Financeiro do membro ------------------------------------------------------

    /// <summary>Histórico financeiro do ano: totais, mês a mês, regularidade do dízimo e última contribuição.</summary>
    [Authorize(Policy = Policies.Financeiro), HttpGet("{id:guid}/financeiro")]
    public async Task<IActionResult> Financeiro(Guid id, [FromQuery] int? ano, CancellationToken ct) => Responder(await financeiro.FinanceiroMembroAsync(id, ano, ct));

    [Authorize(Policy = Policies.Financeiro), HttpGet("{id:guid}/contribuicoes")]
    public async Task<IActionResult> Contribuicoes(Guid id, [FromQuery] FiltroContribuicoes filtro, CancellationToken ct) =>
        Responder(await financeiro.ListarAsync(filtro with { MembroId = id }, ct));

    [Authorize(Policy = Policies.Financeiro), HttpGet("{id:guid}/informe-anual/{ano:int}")]
    public async Task<IActionResult> InformeAnual(Guid id, int ano, CancellationToken ct) => Arquivo(await financeiro.InformeAnualPdfAsync(id, ano, ct));

    // Escalas e indisponibilidades ----------------------------------------------

    /// <summary>Escalas em que a pessoa está, com função e confirmação (padrão: hoje + 60 dias).</summary>
    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}/escalas")]
    public async Task<IActionResult> Escalas(Guid id, [FromQuery] DateOnly? de, [FromQuery] DateOnly? ate, CancellationToken ct) =>
        Responder(await escalas.DoMembroAsync(id, de, ate, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("{id:guid}/indisponibilidades")]
    public async Task<IActionResult> Indisponibilidades(Guid id, CancellationToken ct) => Responder(await ministerios.ListarIndisponibilidadesAsync(id, ct));

    [Authorize(Policy = Policies.Igreja), HttpPost("{id:guid}/indisponibilidades")]
    public async Task<IActionResult> RegistrarIndisponibilidade(Guid id, IndisponibilidadeRequest request, CancellationToken ct) =>
        Criado(await ministerios.RegistrarIndisponibilidadeAsync(id, request, ct));

    [Authorize(Policy = Policies.Igreja), HttpDelete("{id:guid}/indisponibilidades/{indisponibilidadeId:guid}")]
    public async Task<IActionResult> RemoverIndisponibilidade(Guid id, Guid indisponibilidadeId, CancellationToken ct) =>
        Responder(await ministerios.RemoverIndisponibilidadeAsync(id, indisponibilidadeId, ct));
}

[Route("api/v1/cargos")]
public class CargosController(IMembroService service) : ApiControllerBase
{
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] bool incluirInativos, CancellationToken ct) => Responder(await service.ListarCargosAsync(incluirInativos, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost]
    public async Task<IActionResult> Criar(CargoRequest request, CancellationToken ct) => Criado(await service.CriarCargoAsync(request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, CargoRequest request, CancellationToken ct) => Responder(await service.AtualizarCargoAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusCargoAsync(id, request.Ativo, ct));
}
