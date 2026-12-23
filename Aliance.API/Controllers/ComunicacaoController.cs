using Aliance.API.Configurations;
using Aliance.Application.Comunicacao;
using Aliance.Application.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aliance.API.Controllers;

[Route("api/v1/comunicados")]
public class ComunicadosController(IComunicacaoService service) : ApiControllerBase
{
    /// <summary>Conta, sem enviar, quantas pessoas o comunicado alcança e quantas estão sem e-mail.</summary>
    [Authorize(Policy = Policies.Gestao), HttpPost("previa")]
    public async Task<IActionResult> Previa(PreviaComunicadoRequest request, CancellationToken ct) => Responder(await service.PreviaAsync(request, ct));

    /// <summary>Envia um comunicado por e-mail para a igreja, uma congregação, um ministério ou uma classe da EBD.</summary>
    [Authorize(Policy = Policies.Gestao), HttpPost]
    public async Task<IActionResult> Enviar(EnviarComunicadoRequest request, CancellationToken ct) => Responder(await service.EnviarComunicadoAsync(request, ct));
}

[Route("api/v1/emails")]
public class EmailsController(IComunicacaoService service) : ApiControllerBase
{
    /// <summary>Log de e-mails enviados pela igreja (convites, escalas, recibos, comunicados...).</summary>
    [Authorize(Policy = Policies.Administracao), HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroEmails filtro, CancellationToken ct) => Responder(await service.ListarEmailsAsync(filtro, ct));
}

[Route("api/v1/dashboard")]
public class DashboardController(IDashboardService service) : ApiControllerBase
{
    /// <summary>Painel geral. O bloco financeiro só aparece para administração e tesouraria.</summary>
    [Authorize(Policy = Policies.Igreja), HttpGet]
    public async Task<IActionResult> Obter([FromQuery] Guid? congregacaoId, CancellationToken ct) => Responder(await service.ObterAsync(congregacaoId, ct));
}
