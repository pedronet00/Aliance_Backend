using Aliance.Application.Common;
using Aliance.Application.Financeiro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aliance.API.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>200 com o envelope em caso de sucesso; falhas mapeadas pelo código do primeiro erro.</summary>
    protected IActionResult Responder<T>(Result<T> resultado) =>
        resultado.IsSuccess ? Ok(resultado) : StatusCode(StatusDoErro(resultado.Errors), resultado);

    protected IActionResult Criado<T>(Result<T> resultado) =>
        resultado.IsSuccess ? StatusCode(StatusCodes.Status201Created, resultado) : StatusCode(StatusDoErro(resultado.Errors), resultado);

    protected IActionResult Arquivo(ArquivoResponse arquivo) => File(arquivo.Conteudo, arquivo.ContentType, arquivo.NomeArquivo);

    private static int StatusDoErro(IReadOnlyList<ErrorDto> erros) => erros.FirstOrDefault()?.Code switch
    {
        CodigosErro.NaoEncontrado => StatusCodes.Status404NotFound,
        CodigosErro.AcessoNegado => StatusCodes.Status403Forbidden,
        CodigosErro.Conflito => StatusCodes.Status409Conflict,
        CodigosErro.NaoAutenticado => StatusCodes.Status401Unauthorized,
        CodigosErro.Interno => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };
}
