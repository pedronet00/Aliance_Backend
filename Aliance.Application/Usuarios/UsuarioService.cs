using Aliance.Application.Auth;
using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Constants;
using Aliance.Domain.Entities.Identity;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Aliance.Application.Usuarios;

public interface IUsuarioService
{
    Task<Result<List<UsuarioResponse>>> ListarAsync(string? busca, CancellationToken ct);
    Task<Result<UsuarioResponse>> ObterAsync(Guid id, CancellationToken ct);
    Task<Result<UsuarioResponse>> ConvidarAsync(ConvidarUsuarioRequest request, CancellationToken ct);
    Task<Result<UsuarioResponse>> AtualizarAsync(Guid id, AtualizarUsuarioRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusAsync(Guid id, bool ativo, CancellationToken ct);
    Task<Result<bool>> ReenviarConviteAsync(Guid id, CancellationToken ct);
}

public class UsuarioService(
    UserManager<User> userManager,
    IUsuarioQueries queries,
    IRepository<Congregacao> congregacoes,
    IRepository<Membro> membros,
    IRefreshTokenRepository refreshTokens,
    IAuthService authService,
    IUnitOfWork uow,
    ICurrentUser currentUser) : IUsuarioService
{
    public async Task<Result<List<UsuarioResponse>>> ListarAsync(string? busca, CancellationToken ct) =>
        await queries.ListarAsync(currentUser.IgrejaAtual(), busca, null, ct);

    public async Task<Result<UsuarioResponse>> ObterAsync(Guid id, CancellationToken ct) =>
        (await queries.ListarAsync(currentUser.IgrejaAtual(), null, id, ct)).FirstOrDefault() ?? throw new NaoEncontradoException("Usuário");

    public async Task<Result<UsuarioResponse>> ConvidarAsync(ConvidarUsuarioRequest request, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var perfis = ValidarPerfis(request.Perfis);
        await ValidarVinculosAsync(request.CongregacaoId, request.MembroId, null, ct);

        var email = Domain.ValueObjects.Email.Criar(request.Email).Endereco;
        if (await userManager.FindByEmailAsync(email) is not null)
            throw new ConflitoException("Já existe um usuário com este e-mail.");

        var user = new User(request.Nome, email, igrejaId, request.CongregacaoId, request.MembroId);
        var criado = string.IsNullOrWhiteSpace(request.Senha)
            ? await userManager.CreateAsync(user)
            : await userManager.CreateAsync(user, request.Senha);

        if (!criado.Succeeded)
            throw new DomainException(string.Join(" ", criado.Errors.Select(e => e.Description)));

        await userManager.AddToRolesAsync(user, perfis);

        bool? conviteEnviado = string.IsNullOrWhiteSpace(request.Senha)
            ? await authService.EnviarConviteAsync(user, string.Join(", ", perfis), ct)
            : null;

        return (await ObterAsync(user.Id, ct)).Data! with { ConviteEnviado = conviteEnviado };
    }

    public async Task<Result<UsuarioResponse>> AtualizarAsync(Guid id, AtualizarUsuarioRequest request, CancellationToken ct)
    {
        var user = await ObterDaIgrejaAsync(id);
        var perfis = ValidarPerfis(request.Perfis);
        await ValidarVinculosAsync(request.CongregacaoId, request.MembroId, id, ct);

        var atuais = await userManager.GetRolesAsync(user);
        if (user.Id == currentUser.UserId && atuais.Contains(Roles.Administrador) && !perfis.Contains(Roles.Administrador))
            throw new DomainException("Você não pode remover o seu próprio perfil de Administrador.");

        user.Atualizar(request.Nome, request.CongregacaoId, request.MembroId);
        await userManager.UpdateAsync(user);
        await userManager.RemoveFromRolesAsync(user, atuais.Except(perfis));
        await userManager.AddToRolesAsync(user, perfis.Except(atuais));

        // Perfis vão no token: força novo login para valerem.
        await refreshTokens.RevogarTodosDoUsuarioAsync(user.Id, ct);
        await uow.CommitAsync(ct);
        return await ObterAsync(id, ct);
    }

    public async Task<Result<bool>> AlterarStatusAsync(Guid id, bool ativo, CancellationToken ct)
    {
        var user = await ObterDaIgrejaAsync(id);

        if (!ativo && user.Id == currentUser.UserId)
            throw new DomainException("Você não pode desativar o seu próprio usuário.");

        if (ativo) user.Reativar(); else user.Desativar();
        await userManager.UpdateAsync(user);

        if (!ativo)
        {
            await refreshTokens.RevogarTodosDoUsuarioAsync(user.Id, ct);
            await uow.CommitAsync(ct);
        }

        return true;
    }

    public async Task<Result<bool>> ReenviarConviteAsync(Guid id, CancellationToken ct)
    {
        var user = await ObterDaIgrejaAsync(id);

        if (await userManager.HasPasswordAsync(user))
            throw new DomainException("Este usuário já criou a senha. Ele pode usar \"Esqueci minha senha\".");

        var perfis = await userManager.GetRolesAsync(user);
        var enviado = await authService.EnviarConviteAsync(user, string.Join(", ", perfis), ct);

        return enviado ? true : Result<bool>.Failure(new ErrorDto(CodigosErro.Interno, "Não foi possível enviar o convite. Tente novamente em instantes."));
    }

    private async Task<User> ObterDaIgrejaAsync(Guid id)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null || user.IgrejaId != igrejaId)
            throw new NaoEncontradoException("Usuário");

        ValidarEscopo(user.CongregacaoId, "Seu acesso é restrito aos usuários da sua congregação.");
        return user;
    }

    /// <summary>
    /// Quem é restrito a uma congregação só administra usuários dela. Diferente de ValidarCongregacao, aqui
    /// nulo (igreja toda) também é negado: senão a pessoa ampliaria o próprio acesso.
    /// </summary>
    private void ValidarEscopo(Guid? congregacaoId, string mensagem)
    {
        if (currentUser.CongregacaoId is not null && congregacaoId != currentUser.CongregacaoId)
            throw new AcessoNegadoException(mensagem);
    }

    private static List<string> ValidarPerfis(IReadOnlyList<string>? perfis)
    {
        var lista = (perfis ?? []).Select(p => p?.Trim() ?? "").Where(p => p.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

        if (lista.Count == 0)
            throw new DomainException("Informe ao menos um perfil.");

        var invalidos = lista.Where(p => !Roles.DaIgreja.Contains(p)).ToList();
        if (invalidos.Count > 0)
            throw new DomainException($"Perfil inválido: {string.Join(", ", invalidos)}. Use: {string.Join(", ", Roles.DaIgreja)}.");

        return lista.Select(p => Roles.DaIgreja.First(r => r.Equals(p, StringComparison.OrdinalIgnoreCase))).ToList();
    }

    private async Task ValidarVinculosAsync(Guid? congregacaoId, Guid? membroId, Guid? usuarioId, CancellationToken ct)
    {
        ValidarEscopo(congregacaoId, "Seu acesso é restrito à sua congregação: o usuário precisa ficar vinculado a ela.");

        if (congregacaoId is { } cid && cid != Guid.Empty)
            await congregacoes.ObterOuFalharAsync(cid, "Congregação", ct);

        if (membroId is { } mid && mid != Guid.Empty)
        {
            var membro = await membros.ObterOuFalharAsync(mid, "Membro", ct);
            currentUser.ValidarCongregacao(membro.CongregacaoId);

            var igrejaId = currentUser.IgrejaAtual();
            if (userManager.Users.Any(u => u.IgrejaId == igrejaId && u.MembroId == mid && u.Id != usuarioId))
                throw new ConflitoException("Este membro já está vinculado a outro usuário.");
        }
    }
}
