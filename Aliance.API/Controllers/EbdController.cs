using Aliance.API.Configurations;
using Aliance.Application.Common;
using Aliance.Application.Ebd;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aliance.API.Controllers;

[Route("api/v1/ebd")]
public class EbdController(IEbdService service) : ApiControllerBase
{
    // Períodos e lições -----------------------------------------------------------

    [Authorize(Policy = Policies.Igreja), HttpGet("periodos")]
    public async Task<IActionResult> Periodos(CancellationToken ct) => Responder(await service.ListarPeriodosAsync(ct));

    [Authorize(Policy = Policies.Gestao), HttpPost("periodos")]
    public async Task<IActionResult> CriarPeriodo(PeriodoRequest request, CancellationToken ct) => Criado(await service.CriarPeriodoAsync(request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("periodos/{id:guid}")]
    public async Task<IActionResult> AtualizarPeriodo(Guid id, PeriodoRequest request, CancellationToken ct) => Responder(await service.AtualizarPeriodoAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost("periodos/{id:guid}/licoes")]
    public async Task<IActionResult> AdicionarLicao(Guid id, LicaoRequest request, CancellationToken ct) => Responder(await service.AdicionarLicaoAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("periodos/{id:guid}/licoes/{licaoId:guid}")]
    public async Task<IActionResult> AtualizarLicao(Guid id, Guid licaoId, LicaoRequest request, CancellationToken ct) => Responder(await service.AtualizarLicaoAsync(id, licaoId, request, ct));

    /// <summary>Exclui o período e suas lições. Recusado se houver aula registrada com alguma delas.</summary>
    [Authorize(Policy = Policies.Gestao), HttpDelete("periodos/{id:guid}")]
    public async Task<IActionResult> ExcluirPeriodo(Guid id, CancellationToken ct) => Responder(await service.ExcluirPeriodoAsync(id, ct));

    /// <summary>Exclui a lição. Recusado se houver aula registrada com ela.</summary>
    [Authorize(Policy = Policies.Gestao), HttpDelete("periodos/{id:guid}/licoes/{licaoId:guid}")]
    public async Task<IActionResult> ExcluirLicao(Guid id, Guid licaoId, CancellationToken ct) => Responder(await service.ExcluirLicaoAsync(id, licaoId, ct));

    // Classes ---------------------------------------------------------------------

    [Authorize(Policy = Policies.Igreja), HttpGet("classes")]
    public async Task<IActionResult> Classes([FromQuery] Guid? congregacaoId, [FromQuery] bool incluirInativas, CancellationToken ct) =>
        Responder(await service.ListarClassesAsync(congregacaoId, incluirInativas, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("classes/{id:guid}")]
    public async Task<IActionResult> Classe(Guid id, CancellationToken ct) => Responder(await service.ObterClasseAsync(id, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost("classes")]
    public async Task<IActionResult> CriarClasse(ClasseRequest request, CancellationToken ct) => Criado(await service.CriarClasseAsync(request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("classes/{id:guid}")]
    public async Task<IActionResult> AtualizarClasse(Guid id, ClasseRequest request, CancellationToken ct) => Responder(await service.AtualizarClasseAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPatch("classes/{id:guid}/status")]
    public async Task<IActionResult> AlterarStatusClasse(Guid id, AlterarStatusRequest request, CancellationToken ct) => Responder(await service.AlterarStatusClasseAsync(id, request.Ativo, ct));

    [Authorize(Policy = Policies.Gestao), HttpPut("classes/{id:guid}/professores")]
    public async Task<IActionResult> DefinirProfessores(Guid id, DefinirProfessoresRequest request, CancellationToken ct) => Responder(await service.DefinirProfessoresAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpPost("classes/{id:guid}/alunos")]
    public async Task<IActionResult> Matricular(Guid id, MatricularRequest request, CancellationToken ct) => Responder(await service.MatricularAsync(id, request, ct));

    [Authorize(Policy = Policies.Gestao), HttpDelete("classes/{id:guid}/alunos/{membroId:guid}")]
    public async Task<IActionResult> Desmatricular(Guid id, Guid membroId, CancellationToken ct) => Responder(await service.DesmatricularAsync(id, membroId, ct));

    // Aulas -----------------------------------------------------------------------

    /// <summary>Registra a chamada da classe na data (cria ou corrige). Professores da classe também podem registrar.</summary>
    [Authorize(Policy = Policies.Igreja), HttpPost("aulas")]
    public async Task<IActionResult> RegistrarAula(RegistrarAulaRequest request, CancellationToken ct) => Responder(await service.RegistrarAulaAsync(request, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("aulas")]
    public async Task<IActionResult> Aulas([FromQuery] Guid? classeId, [FromQuery] Guid? congregacaoId, [FromQuery] DateOnly? de, [FromQuery] DateOnly? ate, CancellationToken ct) =>
        Responder(await service.ListarAulasAsync(classeId, congregacaoId, de, ate, ct));

    [Authorize(Policy = Policies.Igreja), HttpGet("aulas/{id:guid}")]
    public async Task<IActionResult> Aula(Guid id, CancellationToken ct) => Responder(await service.ObterAulaAsync(id, ct));

    /// <summary>Exclui a aula inteira (chamada, visitantes e oferta).</summary>
    [Authorize(Policy = Policies.Gestao), HttpDelete("aulas/{id:guid}")]
    public async Task<IActionResult> ExcluirAula(Guid id, CancellationToken ct) => Responder(await service.ExcluirAulaAsync(id, ct));

    // Relatórios ------------------------------------------------------------------

    /// <summary>Resumo da escola no domingo (padrão: último domingo), por classe e total.</summary>
    [Authorize(Policy = Policies.Gestao), HttpGet("relatorios/domingo")]
    public async Task<IActionResult> RelatorioDomingo([FromQuery] DateOnly? data, [FromQuery] Guid? congregacaoId, CancellationToken ct) =>
        Responder(await service.RelatorioDomingoAsync(data, congregacaoId, ct));

    /// <summary>Frequência por aluno da classe, com faltas seguidas (acompanhamento pastoral).</summary>
    [Authorize(Policy = Policies.Gestao), HttpGet("relatorios/frequencia")]
    public async Task<IActionResult> Frequencia([FromQuery] Guid classeId, [FromQuery] DateOnly? de, [FromQuery] DateOnly? ate, CancellationToken ct) =>
        Responder(await service.FrequenciaAsync(classeId, de, ate, ct));
}
