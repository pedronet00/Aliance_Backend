using Aliance.Application.Auth;
using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Constants;
using Aliance.Domain.Entities.Identity;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace Aliance.Application.Igrejas;

public interface IIgrejaService
{
    Task<Result<CadastroIgrejaResponse>> CadastrarAsync(CadastroIgrejaRequest request, CancellationToken ct);
    Task<Result<CriarIgrejaResponse>> CriarAsync(CriarIgrejaRequest request, CancellationToken ct);
    Task<Result<List<IgrejaResponse>>> ListarAsync(string? busca, CancellationToken ct);
    Task<Result<IgrejaResponse>> ObterAtualAsync(CancellationToken ct);
    Task<Result<IgrejaResponse>> AtualizarAtualAsync(AtualizarIgrejaRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusAsync(Guid id, bool ativa, CancellationToken ct);

    Task<Result<List<CongregacaoResponse>>> ListarCongregacoesAsync(bool incluirInativas, CancellationToken ct);
    Task<Result<CongregacaoResponse>> ObterCongregacaoAsync(Guid id, CancellationToken ct);
    Task<Result<CongregacaoResponse>> CriarCongregacaoAsync(CongregacaoRequest request, CancellationToken ct);
    Task<Result<CongregacaoResponse>> AtualizarCongregacaoAsync(Guid id, CongregacaoRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusCongregacaoAsync(Guid id, bool ativa, CancellationToken ct);
    Task<Result<CongregacaoResponse>> DefinirDirigenteAsync(Guid id, DefinirDirigenteRequest request, CancellationToken ct);
}

public partial class IgrejaService(
    IRepository<Igreja> igrejas,
    IRepository<Congregacao> congregacoes,
    IRepository<Membro> membros,
    IIgrejaQueries queries,
    UserManager<User> userManager,
    IAuthService authService,
    IUnitOfWork uow,
    ICurrentUser currentUser,
    IMemoryCache cache,
    ILogger<IgrejaService> logger) : IIgrejaService
{
    public async Task<Result<CriarIgrejaResponse>> CriarAsync(CriarIgrejaRequest request, CancellationToken ct)
    {
        if (request.Administrador is null)
            throw new DomainException("Informe o administrador da igreja.");

        var emailAdmin = Domain.ValueObjects.Email.Criar(request.Administrador.Email).Endereco;
        if (await userManager.FindByEmailAsync(emailAdmin) is not null)
            throw new ConflitoException("Já existe um usuário com o e-mail do administrador.");

        var igreja = new Igreja(request.Nome, request.NomeCurto, request.Cnpj, request.Email, request.Telefone,
            request.Endereco.ParaDominio(), request.LogoUrl);
        var (sede, admin) = await CriarComAdministradorAsync(igreja, request.NomeSede, request.Administrador.Nome, emailAdmin, request.Administrador.Senha, ct);

        var convite = string.IsNullOrWhiteSpace(request.Administrador.Senha) && await authService.EnviarConviteAsync(admin, Roles.Administrador, ct);
        var response = await queries.ObterAsync(igreja.Id, ct) ?? throw new NaoEncontradoException("Igreja");
        return new CriarIgrejaResponse(response, sede.Id, admin.Id, convite);
    }

    public async Task<Result<CadastroIgrejaResponse>> CadastrarAsync(CadastroIgrejaRequest r, CancellationToken ct)
    {
        if (currentUser.Autenticado)
            throw new AcessoNegadoException("Saia da sua conta para cadastrar uma nova igreja.");

        var nomeIgreja = NomeSemLink(r.NomeIgreja, "Nome da igreja", 120);
        var nomeResponsavel = NomeSemLink(r.NomeResponsavel, "Nome do responsável", 150);
        var email = Domain.ValueObjects.Email.Criar(r.Email).Endereco;

        // Não revela na tela quais e-mails têm conta: a orientação vai para a caixa de entrada do dono.
        if (await userManager.FindByEmailAsync(email) is { } existente)
            return new CadastroIgrejaResponse(await authService.EnviarContaExistenteAsync(existente, ct));

        var igreja = new Igreja(nomeIgreja, null, null, null, r.Telefone, null, null);
        User admin;
        try
        {
            (_, admin) = await CriarComAdministradorAsync(igreja, null, nomeResponsavel, email, null, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Envio duplo do formulário: o outro pedido gravou primeiro e já está mandando o e-mail.
            if (await userManager.FindByEmailAsync(email) is null)
                throw;
            throw new ConflitoException("Este cadastro já está sendo processado. Confira o seu e-mail em instantes.");
        }

        return new CadastroIgrejaResponse(await authService.EnviarConfirmacaoCadastroAsync(admin, igreja.Nome, ct));
    }

    /// <summary>O cadastro é público e estes textos vão no e-mail: sem links, para não servir de envio de spam ou golpe.</summary>
    private static string NomeSemLink(string valor, string campo, int max)
    {
        var texto = Guard.Obrigatorio(valor, campo, max);
        return PareceLink().IsMatch(texto) ? throw new DomainException($"{campo} não pode conter links.") : texto;
    }

    [GeneratedRegex(@"[/\\@]|www\.|\.(com|net|org|br|io|app|site|online|xyz|info|me|co)\b", RegexOptions.IgnoreCase)]
    private static partial Regex PareceLink();

    /// <summary>Grava igreja, sede e administrador juntos: ou tudo, ou nada.</summary>
    private async Task<(Congregacao Sede, User Admin)> CriarComAdministradorAsync(Igreja igreja, string? nomeSede, string nomeAdmin, string emailAdmin,
        string? senha, CancellationToken ct)
    {
        var sede = igreja.CriarSede(nomeSede);

        await uow.BeginTransactionAsync(ct);
        try
        {
            igrejas.Adicionar(igreja);
            await uow.CommitAsync(ct);

            var admin = new User(nomeAdmin, emailAdmin, igreja.Id, congregacaoId: null, membroId: null);
            var criado = string.IsNullOrWhiteSpace(senha)
                ? await userManager.CreateAsync(admin)
                : await userManager.CreateAsync(admin, senha);

            if (!criado.Succeeded)
                throw new DomainException(string.Join(" ", criado.Errors.Select(e => e.Description)));

            await userManager.AddToRoleAsync(admin, Roles.Administrador);
            await uow.CommitTransactionAsync(ct);

            logger.LogInformation("Igreja {IgrejaId} criada com administrador {UserId}.", igreja.Id, admin.Id);
            return (sede, admin);
        }
        catch
        {
            await uow.RollbackTransactionAsync(ct);
            throw;
        }
    }

    public async Task<Result<List<IgrejaResponse>>> ListarAsync(string? busca, CancellationToken ct) =>
        await queries.ListarAsync(busca, ct);

    public async Task<Result<IgrejaResponse>> ObterAtualAsync(CancellationToken ct) =>
        await queries.ObterAsync(currentUser.IgrejaAtual(), ct) ?? throw new NaoEncontradoException("Igreja");

    public async Task<Result<IgrejaResponse>> AtualizarAtualAsync(AtualizarIgrejaRequest request, CancellationToken ct)
    {
        var igreja = await igrejas.ObterOuFalharAsync(currentUser.IgrejaAtual(), "Igreja", ct);
        igreja.Atualizar(request.Nome, request.NomeCurto, request.Cnpj, request.Email, request.Telefone, request.Endereco.ParaDominio(), request.LogoUrl);
        await uow.CommitAsync(ct);
        cache.Remove($"marca:{igreja.Id}");
        return await ObterAtualAsync(ct);
    }

    public async Task<Result<bool>> AlterarStatusAsync(Guid id, bool ativa, CancellationToken ct)
    {
        var igreja = await igrejas.ObterOuFalharAsync(id, "Igreja", ct);
        if (ativa) igreja.Reativar(); else igreja.Inativar();
        await uow.CommitAsync(ct);
        return true;
    }

    public async Task<Result<List<CongregacaoResponse>>> ListarCongregacoesAsync(bool incluirInativas, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.ListarCongregacoesAsync(incluirInativas, currentUser.CongregacaoId, ct);
    }

    public async Task<Result<CongregacaoResponse>> ObterCongregacaoAsync(Guid id, CancellationToken ct)
    {
        currentUser.ValidarCongregacao(id);
        var lista = await queries.ListarCongregacoesAsync(incluirInativas: true, somente: id, ct);
        return lista.FirstOrDefault() ?? throw new NaoEncontradoException("Congregação");
    }

    public async Task<Result<CongregacaoResponse>> CriarCongregacaoAsync(CongregacaoRequest request, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        if (currentUser.CongregacaoId is not null)
            throw new AcessoNegadoException("Somente usuários com acesso à igreja toda podem criar congregações.");

        await ValidarNomeUnicoAsync(request.Nome, null, ct);

        var congregacao = new Congregacao(igrejaId, request.Nome, ehSede: false, request.Endereco.ParaDominio(), request.Telefone, request.Email, request.DataFundacao);
        congregacoes.Adicionar(congregacao);
        await uow.CommitAsync(ct);
        return await ObterCongregacaoAsync(congregacao.Id, ct);
    }

    public async Task<Result<CongregacaoResponse>> AtualizarCongregacaoAsync(Guid id, CongregacaoRequest request, CancellationToken ct)
    {
        var congregacao = await congregacoes.ObterOuFalharAsync(id, "Congregação", ct);
        currentUser.ValidarCongregacao(id);
        await ValidarNomeUnicoAsync(request.Nome, id, ct);

        congregacao.Atualizar(request.Nome, request.Endereco.ParaDominio(), request.Telefone, request.Email, request.DataFundacao);
        await uow.CommitAsync(ct);
        return await ObterCongregacaoAsync(id, ct);
    }

    public async Task<Result<bool>> AlterarStatusCongregacaoAsync(Guid id, bool ativa, CancellationToken ct)
    {
        var congregacao = await congregacoes.ObterOuFalharAsync(id, "Congregação", ct);
        currentUser.ValidarCongregacao(id);

        if (!ativa && await membros.ExisteAsync(m => m.CongregacaoId == id && m.Status == Domain.Enums.StatusMembro.Ativo, ct))
            throw new DomainException("Transfira os membros ativos para outra congregação antes de inativá-la.");

        if (ativa) congregacao.Reativar(); else congregacao.Inativar();
        await uow.CommitAsync(ct);
        return true;
    }

    public async Task<Result<CongregacaoResponse>> DefinirDirigenteAsync(Guid id, DefinirDirigenteRequest request, CancellationToken ct)
    {
        var congregacao = await congregacoes.ObterOuFalharAsync(id, "Congregação", ct);
        currentUser.ValidarCongregacao(id);

        var membro = await membros.ObterOpcionalAsync(request.MembroId, "Membro", ct);
        if (membro is not null && !membro.Ativo)
            throw new DomainException("O dirigente deve ser um membro ativo.");

        congregacao.DefinirDirigente(membro?.Id);
        await uow.CommitAsync(ct);
        return await ObterCongregacaoAsync(id, ct);
    }

    private async Task ValidarNomeUnicoAsync(string nome, Guid? ignorarId, CancellationToken ct)
    {
        var texto = nome?.Trim() ?? "";
        if (await congregacoes.ExisteAsync(c => c.Nome == texto && c.Id != ignorarId, ct))
            throw new ConflitoException($"Já existe uma congregação chamada '{texto}'.");
    }
}
