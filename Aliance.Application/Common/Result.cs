namespace Aliance.Application.Common;

public sealed record ErrorDto(string Code, string Message, string? Target = null);

/// <summary>Envelope padrão das respostas (mesmo contrato do OdonTech): sucesso + dados, ou lista de erros.</summary>
public class Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Data { get; }
    public IReadOnlyList<ErrorDto> Errors { get; }

    private Result(bool isSuccess, T? data, IEnumerable<ErrorDto> errors)
    {
        IsSuccess = isSuccess;
        Data = data;
        Errors = errors.ToList().AsReadOnly();
    }

    public static Result<T> Success(T value) => new(true, value, []);
    public static Result<T> Failure(params ErrorDto[] errors) => new(false, default, errors);
    public static Result<T> Failure(IEnumerable<ErrorDto> errors) => new(false, default, errors);

    public static implicit operator Result<T>(T value) => Success(value);
}

public static class CodigosErro
{
    public const string Validacao = "VALIDATION";
    public const string RegraDeNegocio = "DOMAIN_VALIDATION";
    public const string NaoEncontrado = "NOT_FOUND";
    public const string AcessoNegado = "FORBIDDEN";
    public const string Conflito = "CONFLICT";
    public const string NaoAutenticado = "UNAUTHORIZED";
    public const string Interno = "INTERNAL_ERROR";
}

public sealed record PagedResult<T>(IReadOnlyList<T> Itens, int Pagina, int TamanhoPagina, int Total)
{
    public int TotalPaginas => TamanhoPagina == 0 ? 0 : (int)Math.Ceiling(Total / (double)TamanhoPagina);
}

/// <summary>Parâmetros de paginação (query string). Tamanho limitado a 200.</summary>
public record Paginacao
{
    private int _pagina = 1;
    private int _tamanho = 30;

    public int Pagina { get => _pagina; init => _pagina = Math.Max(1, value); }
    public int TamanhoPagina { get => _tamanho; init => _tamanho = Math.Clamp(value, 1, 200); }

    public int Pular => (Pagina - 1) * TamanhoPagina;
}
