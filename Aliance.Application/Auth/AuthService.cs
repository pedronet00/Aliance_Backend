using Aliance.Application.Common;
using Aliance.Application.Configurations;
using Aliance.Application.Emails;
using Aliance.Domain.Common;
using Aliance.Domain.Constants;
using Aliance.Domain.Entities.Identity;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Buffers.Text;
using System.Text;

namespace Aliance.Application.Auth;

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct);
    Task<Result<LoginResponse>> RefreshAsync(RefreshRequest request, CancellationToken ct);
    Task<Result<bool>> LogoutAsync(RefreshRequest request, CancellationToken ct);
    Task<Result<LoginResponse>> SelecionarIgrejaAsync(SelecionarIgrejaRequest request, CancellationToken ct);
    Task<Result<UsuarioLogadoResponse>> MeAsync(CancellationToken ct);
    /// <summary>Troca a senha, encerra as outras sessões e devolve novos tokens para a atual.</summary>
    Task<Result<LoginResponse>> AlterarSenhaAsync(AlterarSenhaRequest request, CancellationToken ct);
    Task<Result<bool>> EsqueciSenhaAsync(EsqueciSenhaRequest request, CancellationToken ct);
    Task<Result<bool>> RedefinirSenhaAsync(DefinirSenhaRequest request, CancellationToken ct);
    Task<Result<bool>> DefinirSenhaConviteAsync(DefinirSenhaRequest request, CancellationToken ct);

    /// <summary>Monta o link de criação de senha e envia o convite (usado no cadastro de usuários e igrejas).</summary>
    Task<bool> EnviarConviteAsync(User user, string perfil, CancellationToken ct);

    /// <summary>Cadastro público de igreja: link para o responsável confirmar o e-mail criando a senha.</summary>
    Task<bool> EnviarConfirmacaoCadastroAsync(User user, string nomeIgreja, CancellationToken ct);

    /// <summary>Cadastro com e-mail que já tem conta: reenvia o link, se a senha nunca foi criada, ou orienta a entrar.</summary>
    Task<bool> EnviarContaExistenteAsync(User user, CancellationToken ct);
}

public class AuthService(
    UserManager<User> userManager,
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokens,
    IRepository<Igreja> igrejas,
    IRepository<Congregacao> congregacoes,
    IUnitOfWork uow,
    ICurrentUser currentUser,
    IEmailService emailService,
    IMarcaService marcaService,
    IOptions<EmailOptions> emailOptions,
    ILogger<AuthService> logger) : IAuthService
{
    private const string CredenciaisInvalidas = "E-mail ou senha inválidos.";
    private const string LinkInvalido = "Link inválido ou expirado. Solicite um novo.";

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
            return Falha<LoginResponse>(CodigosErro.Validacao, "Informe e-mail e senha.");

        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
            return Falha<LoginResponse>(CodigosErro.NaoAutenticado, CredenciaisInvalidas);

        if (await userManager.IsLockedOutAsync(user))
            return Falha<LoginResponse>(CodigosErro.NaoAutenticado, "Muitas tentativas inválidas. Tente novamente em alguns minutos ou redefina a senha.");

        if (!await userManager.CheckPasswordAsync(user, request.Senha))
        {
            await userManager.AccessFailedAsync(user);
            return Falha<LoginResponse>(CodigosErro.NaoAutenticado, CredenciaisInvalidas);
        }

        var bloqueio = await ValidarAcessoAsync(user, ct);
        if (bloqueio is not null)
            return Falha<LoginResponse>(CodigosErro.NaoAutenticado, bloqueio);

        await userManager.ResetAccessFailedCountAsync(user);
        await refreshTokens.RegistrarAcessoAsync(user.Id, ct);

        logger.LogInformation("Login do usuário {UserId}.", user.Id);
        return await EmitirAsync(user, igrejaSelecionada: null, ct);
    }

    public async Task<Result<LoginResponse>> RefreshAsync(RefreshRequest request, CancellationToken ct)
    {
        var atual = string.IsNullOrWhiteSpace(request.RefreshToken)
            ? null
            : await refreshTokens.ObterPorHashAsync(RefreshToken.Hash(request.RefreshToken), ct);

        if (atual is null || !atual.Valido)
            return Falha<LoginResponse>(CodigosErro.NaoAutenticado, "Sessão expirada. Faça login novamente.");

        var user = await userManager.FindByIdAsync(atual.UserId.ToString());
        var bloqueio = user is null ? "Usuário não encontrado." : await ValidarAcessoAsync(user, ct);

        atual.Revogar();

        if (bloqueio is not null)
        {
            await uow.CommitAsync(ct);
            return Falha<LoginResponse>(CodigosErro.NaoAutenticado, bloqueio);
        }

        return await EmitirAsync(user!, atual.IgrejaSelecionadaId, ct);
    }

    public async Task<Result<bool>> LogoutAsync(RefreshRequest request, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var token = await refreshTokens.ObterPorHashAsync(RefreshToken.Hash(request.RefreshToken), ct);
            if (token is not null && token.UserId == currentUser.UserId)
            {
                token.Revogar();
                await uow.CommitAsync(ct);
            }
        }

        return true;
    }

    public async Task<Result<LoginResponse>> SelecionarIgrejaAsync(SelecionarIgrejaRequest request, CancellationToken ct)
    {
        if (!currentUser.EhSuperAdmin())
            throw new AcessoNegadoException("Somente o SuperAdmin pode alternar entre igrejas.");

        var user = await userManager.FindByIdAsync(currentUser.UsuarioAtual().ToString()) ?? throw new NaoEncontradoException("Usuário");

        if (request.IgrejaId is { } igrejaId && await igrejas.ObterPorIdAsync(igrejaId, ct) is null)
            throw new NaoEncontradoException("Igreja");

        return await EmitirAsync(user, request.IgrejaId, ct);
    }

    public async Task<Result<UsuarioLogadoResponse>> MeAsync(CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(currentUser.UsuarioAtual().ToString()) ?? throw new NaoEncontradoException("Usuário");
        var perfis = await userManager.GetRolesAsync(user);
        return await MontarUsuarioAsync(user, perfis, currentUser.IgrejaId, ct);
    }

    public async Task<Result<LoginResponse>> AlterarSenhaAsync(AlterarSenhaRequest request, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(currentUser.UsuarioAtual().ToString()) ?? throw new NaoEncontradoException("Usuário");
        var resultado = await userManager.ChangePasswordAsync(user, request.SenhaAtual ?? "", request.NovaSenha ?? "");

        if (!resultado.Succeeded)
            return FalhaIdentity<LoginResponse>(resultado);

        await refreshTokens.RevogarTodosDoUsuarioAsync(user.Id, ct);
        return await EmitirAsync(user, currentUser.IgrejaId, ct);
    }

    public async Task<Result<bool>> EsqueciSenhaAsync(EsqueciSenhaRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return Falha<bool>(CodigosErro.Validacao, "Informe o e-mail.");

        var user = await userManager.FindByEmailAsync(request.Email.Trim());

        // Resposta igual com ou sem conta: não revela quais e-mails estão cadastrados.
        if (user is null || !user.Ativo || string.IsNullOrWhiteSpace(user.Email))
        {
            logger.LogInformation("Recuperação de senha solicitada para e-mail sem conta ativa.");
            return true;
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var url = MontarUrl("redefinir-senha", user.Email, token);
        var marca = await marcaService.ObterAsync(user.IgrejaId, ct);

        await emailService.EnviarAsync(
            EmailTemplates.RecuperacaoSenha(marca, user.Email, user.Nome, url, TokenProviders.ValidadeRedefinicaoMinutos),
            new EmailContexto(user.IgrejaId, CategoriaEmail.RecuperacaoSenha, user.Id), ct);

        return true;
    }

    public async Task<Result<bool>> RedefinirSenhaAsync(DefinirSenhaRequest request, CancellationToken ct)
    {
        var (user, token) = await LerLinkAsync(request);
        if (user is null || token is null)
            return Falha<bool>(CodigosErro.RegraDeNegocio, LinkInvalido);

        var resultado = await userManager.ResetPasswordAsync(user, token, request.NovaSenha ?? "");
        if (!resultado.Succeeded)
            return resultado.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken))
                ? Falha<bool>(CodigosErro.RegraDeNegocio, LinkInvalido)
                : FalhaIdentity<bool>(resultado);

        // Quem pediu a troca provavelmente errou a senha várias vezes; e, se a senha vazou, derruba as sessões.
        await userManager.ResetAccessFailedCountAsync(user);
        await userManager.SetLockoutEndDateAsync(user, null);
        await refreshTokens.RevogarTodosDoUsuarioAsync(user.Id, ct);
        await uow.CommitAsync(ct);

        logger.LogInformation("Senha redefinida pelo link de recuperação para o usuário {UserId}.", user.Id);
        return true;
    }

    public async Task<Result<bool>> DefinirSenhaConviteAsync(DefinirSenhaRequest request, CancellationToken ct)
    {
        var (user, token) = await LerLinkAsync(request);
        if (user is null || token is null || !user.Ativo
            || !await userManager.VerifyUserTokenAsync(user, TokenProviders.Convite, TokenProviders.PropositoConvite, token))
            return Falha<bool>(CodigosErro.RegraDeNegocio, LinkInvalido);

        if (await userManager.HasPasswordAsync(user))
            return Falha<bool>(CodigosErro.RegraDeNegocio, "A senha deste usuário já foi criada. Use \"Esqueci minha senha\" se precisar trocá-la.");

        var resultado = await userManager.AddPasswordAsync(user, request.NovaSenha ?? "");
        if (!resultado.Succeeded)
            return FalhaIdentity<bool>(resultado);

        user.EmailConfirmed = true;
        await userManager.UpdateAsync(user);

        logger.LogInformation("Senha criada pelo convite para o usuário {UserId}.", user.Id);
        return true;
    }

    public async Task<bool> EnviarConfirmacaoCadastroAsync(User user, string nomeIgreja, CancellationToken ct) =>
        await emailService.EnviarAsync(
            EmailTemplates.CadastroIgreja(user.Email!, user.Nome, nomeIgreja, await UrlConviteAsync(user), TokenProviders.ValidadeConviteMinutos),
            new EmailContexto(user.IgrejaId, CategoriaEmail.Convite, user.Id), ct);

    public async Task<bool> EnviarContaExistenteAsync(User user, CancellationToken ct)
    {
        if (user.Ativo && user.IgrejaId is { } igrejaId && !await userManager.HasPasswordAsync(user))
        {
            var igreja = await igrejas.ObterOuFalharAsync(igrejaId, "Igreja", ct);
            return await EnviarConfirmacaoCadastroAsync(user, igreja.Nome, ct);
        }

        var baseUrl = emailOptions.Value.FrontendUrl.TrimEnd('/');
        return await emailService.EnviarAsync(EmailTemplates.ContaExistente(user.Email!, user.Nome, baseUrl),
            new EmailContexto(user.IgrejaId, CategoriaEmail.Convite, user.Id), ct);
    }

    private async Task<string> UrlConviteAsync(User user) => MontarUrl("definir-senha", user.Email!,
        await userManager.GenerateUserTokenAsync(user, TokenProviders.Convite, TokenProviders.PropositoConvite));

    public async Task<bool> EnviarConviteAsync(User user, string perfil, CancellationToken ct)
    {
        var url = await UrlConviteAsync(user);
        var marca = await marcaService.ObterAsync(user.IgrejaId, ct);

        return await emailService.EnviarAsync(
            EmailTemplates.Convite(marca, user.Email!, user.Nome, perfil, url, TokenProviders.ValidadeConviteMinutos),
            new EmailContexto(user.IgrejaId, CategoriaEmail.Convite, user.Id), ct);
    }

    // ---------------------------------------------------------------------

    private async Task<string?> ValidarAcessoAsync(User user, CancellationToken ct)
    {
        if (!user.Ativo)
            return "Usuário desativado. Procure o administrador da igreja.";

        if (user.IgrejaId is { } igrejaId)
        {
            var igreja = await igrejas.ObterPorIdAsync(igrejaId, ct);
            if (igreja is null || !igreja.Ativa)
                return "O acesso desta igreja está suspenso.";
        }
        else if (!await userManager.IsInRoleAsync(user, Roles.SuperAdmin))
        {
            return "Usuário sem igreja vinculada.";
        }

        return null;
    }

    private async Task<Result<LoginResponse>> EmitirAsync(User user, Guid? igrejaSelecionada, CancellationToken ct)
    {
        var perfis = await userManager.GetRolesAsync(user);
        var igrejaId = perfis.Contains(Roles.SuperAdmin) ? igrejaSelecionada : user.IgrejaId;

        var access = tokenService.Gerar(user, perfis, igrejaId);
        var (refresh, valor) = RefreshToken.Gerar(user.Id, tokenService.ValidadeRefreshToken, perfis.Contains(Roles.SuperAdmin) ? igrejaSelecionada : null);

        refreshTokens.Adicionar(refresh);
        await uow.CommitAsync(ct);

        var usuario = await MontarUsuarioAsync(user, perfis, igrejaId, ct);
        return new LoginResponse(access.Token, access.ExpiraEm, valor, usuario);
    }

    private async Task<UsuarioLogadoResponse> MontarUsuarioAsync(User user, IList<string> perfis, Guid? igrejaId, CancellationToken ct)
    {
        var igreja = igrejaId is null ? null : await igrejas.ObterPorIdAsync(igrejaId.Value, ct);
        var congregacao = user.CongregacaoId is null ? null : await congregacoes.ObterPorIdAsync(user.CongregacaoId.Value, ct);

        return new UsuarioLogadoResponse(user.Id, user.Nome, user.Email!, perfis.ToList(), igrejaId, igreja?.NomeExibicao,
            user.CongregacaoId, congregacao?.Nome, user.MembroId);
    }

    private async Task<(User? User, string? Token)> LerLinkAsync(DefinirSenhaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Token))
            return (null, null);

        var user = await userManager.FindByEmailAsync(request.Email.Trim());

        try
        {
            var token = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(request.Token.Trim()));
            return (user, token);
        }
        catch (FormatException)
        {
            return (user, null);
        }
    }

    private string MontarUrl(string rota, string email, string token)
    {
        var tokenUrl = Base64Url.EncodeToString(Encoding.UTF8.GetBytes(token));
        var baseUrl = emailOptions.Value.FrontendUrl.TrimEnd('/');
        return $"{baseUrl}/{rota}?email={Uri.EscapeDataString(email)}&token={tokenUrl}";
    }

    private static Result<T> Falha<T>(string codigo, string mensagem) => Result<T>.Failure(new ErrorDto(codigo, mensagem));

    private static Result<T> FalhaIdentity<T>(IdentityResult resultado) =>
        Result<T>.Failure(resultado.Errors.Select(e => new ErrorDto(CodigosErro.Validacao, e.Description)));
}
