using Aliance.Domain.Constants;

namespace Aliance.Application.Common;

/// <summary>Usuário da requisição atual, lido do token (claims user_id, igreja_id, congregacao_id, membro_id, roles).</summary>
public interface ICurrentUser
{
    bool Autenticado { get; }
    Guid? UserId { get; }
    string? Nome { get; }
    Guid? IgrejaId { get; }
    Guid? CongregacaoId { get; }
    Guid? MembroId { get; }
    bool EstaNoPerfil(string perfil);
}

public static class CurrentUserExtensions
{
    public static bool EhSuperAdmin(this ICurrentUser user) => user.EstaNoPerfil(Roles.SuperAdmin);

    public static bool EhAdministrador(this ICurrentUser user) =>
        user.EhSuperAdmin() || user.EstaNoPerfil(Roles.Administrador);

    /// <summary>Administrador ou secretaria: gestão geral (membresia, cultos, ministérios).</summary>
    public static bool EhGestao(this ICurrentUser user) =>
        user.EhAdministrador() || user.EstaNoPerfil(Roles.Secretaria);

    /// <summary>Igreja da requisição. SuperAdmin precisa ter selecionado uma igreja.</summary>
    public static Guid IgrejaAtual(this ICurrentUser user) =>
        user.IgrejaId ?? throw new AcessoNegadoException(user.EhSuperAdmin()
            ? "Selecione uma igreja para realizar esta operação."
            : "Usuário sem igreja vinculada.");

    public static Guid UsuarioAtual(this ICurrentUser user) =>
        user.UserId ?? throw new AcessoNegadoException("Usuário não identificado.");

    /// <summary>
    /// Resolve a congregação de trabalho: usuário restrito a uma congregação só atua nela
    /// (pedir outra é negado); usuário da igreja toda usa a informada (ou nenhuma = todas).
    /// </summary>
    public static Guid? CongregacaoEscopo(this ICurrentUser user, Guid? solicitada)
    {
        if (user.CongregacaoId is null)
            return solicitada == Guid.Empty ? null : solicitada;

        if (solicitada is not null && solicitada != Guid.Empty && solicitada != user.CongregacaoId)
            throw new AcessoNegadoException("Seu acesso é restrito à sua congregação.");

        return user.CongregacaoId;
    }

    /// <summary>Garante que um registro de uma congregação está no escopo do usuário.</summary>
    public static void ValidarCongregacao(this ICurrentUser user, Guid? congregacaoId)
    {
        if (user.CongregacaoId is not null && congregacaoId is not null && congregacaoId != user.CongregacaoId)
            throw new AcessoNegadoException("Seu acesso é restrito à sua congregação.");
    }

    /// <summary>Congregação obrigatória para criar registros: a do usuário restrito ou a informada.</summary>
    public static Guid CongregacaoParaCadastro(this ICurrentUser user, Guid? solicitada) =>
        user.CongregacaoEscopo(solicitada) ?? throw new Aliance.Domain.Common.DomainException("Informe a congregação.");
}
