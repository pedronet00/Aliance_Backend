using Aliance.Domain.Entities.Identity;

namespace Aliance.Application.Auth;

public sealed record AccessToken(string Token, DateTime ExpiraEm);

public interface ITokenService
{
    /// <param name="igrejaId">Igreja do token: a do usuário, ou a selecionada pelo SuperAdmin.</param>
    AccessToken Gerar(User user, IEnumerable<string> perfis, Guid? igrejaId);

    TimeSpan ValidadeRefreshToken { get; }
}

/// <summary>Nomes de provedores de token do Identity.</summary>
public static class TokenProviders
{
    /// <summary>Token do convite (criar a primeira senha), com validade maior que o de redefinição.</summary>
    public const string Convite = "Convite";
    public const string PropositoConvite = "DefinirSenhaConvite";

    public const int ValidadeConviteMinutos = 72 * 60;
    public const int ValidadeRedefinicaoMinutos = 60;
}
