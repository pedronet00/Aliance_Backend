using Aliance.Application.Common;
using Aliance.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;

namespace Aliance.API.Configurations;

/// <summary>
/// Converte exceções no mesmo envelope <see cref="Result{T}"/> das respostas normais.
/// Regras de negócio (DomainException) viram 400; não encontrado 404; acesso 403; conflito 409; o resto 500 (logado).
/// </summary>
public class ExceptionHandler(ILogger<ExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, codigo, mensagem) = exception switch
        {
            DomainException e => (StatusCodes.Status400BadRequest, CodigosErro.RegraDeNegocio, e.Message),
            NaoEncontradoException e => (StatusCodes.Status404NotFound, CodigosErro.NaoEncontrado, e.Message),
            AcessoNegadoException e => (StatusCodes.Status403Forbidden, CodigosErro.AcessoNegado, e.Message),
            ConflitoException e => (StatusCodes.Status409Conflict, CodigosErro.Conflito, e.Message),
            BadHttpRequestException or JsonException => (StatusCodes.Status400BadRequest, CodigosErro.Validacao, "Requisição inválida."),
            OperationCanceledException when ct.IsCancellationRequested => (499, CodigosErro.Interno, "Requisição cancelada."),
            _ => (StatusCodes.Status500InternalServerError, CodigosErro.Interno, "Erro inesperado. Tente novamente em instantes.")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Erro não tratado em {Metodo} {Caminho}", context.Request.Method, context.Request.Path);

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(Result<object>.Failure(new ErrorDto(codigo, mensagem)), ct);
        return true;
    }
}
