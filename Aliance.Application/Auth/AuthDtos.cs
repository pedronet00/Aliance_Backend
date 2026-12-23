namespace Aliance.Application.Auth;

public sealed record LoginRequest(string Email, string Senha);
public sealed record RefreshRequest(string RefreshToken);
public sealed record EsqueciSenhaRequest(string Email);

/// <summary>Usado tanto na redefinição (esqueci a senha) quanto na criação de senha do convite.</summary>
public sealed record DefinirSenhaRequest(string Email, string Token, string NovaSenha);

public sealed record AlterarSenhaRequest(string SenhaAtual, string NovaSenha);
public sealed record SelecionarIgrejaRequest(Guid? IgrejaId);

public sealed record UsuarioLogadoResponse(
    Guid Id,
    string Nome,
    string Email,
    IReadOnlyList<string> Perfis,
    Guid? IgrejaId,
    string? IgrejaNome,
    Guid? CongregacaoId,
    string? CongregacaoNome,
    Guid? MembroId);

public sealed record LoginResponse(string AccessToken, DateTime ExpiraEm, string RefreshToken, UsuarioLogadoResponse Usuario);
