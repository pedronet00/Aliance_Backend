using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Constants;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Entities.Ministerios;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;

namespace Aliance.Application.Ministerios;

public interface IMinisterioService
{
    Task<Result<List<MinisterioResumoResponse>>> ListarAsync(Guid? congregacaoId, bool incluirInativos, CancellationToken ct);
    Task<Result<MinisterioResponse>> ObterAsync(Guid id, CancellationToken ct);
    Task<Result<MinisterioResponse>> CriarAsync(MinisterioRequest request, CancellationToken ct);
    Task<Result<MinisterioResponse>> AtualizarAsync(Guid id, MinisterioRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusAsync(Guid id, bool ativo, CancellationToken ct);

    Task<Result<MinisterioResponse>> AdicionarFuncaoAsync(Guid id, FuncaoRequest request, CancellationToken ct);
    Task<Result<MinisterioResponse>> RemoverFuncaoAsync(Guid id, Guid funcaoId, CancellationToken ct);
    Task<Result<MinisterioResponse>> AdicionarIntegranteAsync(Guid id, IntegranteRequest request, CancellationToken ct);
    Task<Result<MinisterioResponse>> AtualizarIntegranteAsync(Guid id, Guid integranteId, AtualizarIntegranteRequest request, CancellationToken ct);
    Task<Result<MinisterioResponse>> RemoverIntegranteAsync(Guid id, Guid integranteId, CancellationToken ct);

    Task<Result<List<IndisponibilidadeResponse>>> ListarIndisponibilidadesAsync(Guid membroId, CancellationToken ct);
    Task<Result<IndisponibilidadeResponse>> RegistrarIndisponibilidadeAsync(Guid membroId, IndisponibilidadeRequest request, CancellationToken ct);
    Task<Result<bool>> RemoverIndisponibilidadeAsync(Guid membroId, Guid id, CancellationToken ct);
}

public class MinisterioService(
    IRepository<Ministerio> ministerios,
    IRepository<Membro> membros,
    IRepository<Congregacao> congregacoes,
    IRepository<Indisponibilidade> indisponibilidades,
    IMinisterioQueries queries,
    IUnitOfWork uow,
    ICurrentUser currentUser) : IMinisterioService
{
    public async Task<Result<List<MinisterioResumoResponse>>> ListarAsync(Guid? congregacaoId, bool incluirInativos, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.MinisteriosAsync(currentUser.CongregacaoEscopo(congregacaoId), incluirInativos, ct);
    }

    public async Task<Result<MinisterioResponse>> ObterAsync(Guid id, CancellationToken ct)
    {
        var ministerio = await queries.MinisterioAsync(id, ct) ?? throw new NaoEncontradoException("Ministério");
        currentUser.ValidarCongregacao(ministerio.CongregacaoId);
        return ministerio;
    }

    public async Task<Result<MinisterioResponse>> CriarAsync(MinisterioRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var congregacaoId = currentUser.CongregacaoEscopo(r.CongregacaoId);
        if (congregacaoId is not null)
            await congregacoes.ObterOuFalharAsync(congregacaoId.Value, "Congregação", ct);

        await ValidarNomeUnicoAsync(r.Nome, congregacaoId, null, ct);

        var ministerio = new Ministerio(igrejaId, congregacaoId, r.Nome, r.Descricao, r.EhLouvor);
        ministerios.Adicionar(ministerio);
        await uow.CommitAsync(ct);
        return await ObterAsync(ministerio.Id, ct);
    }

    public async Task<Result<MinisterioResponse>> AtualizarAsync(Guid id, MinisterioRequest r, CancellationToken ct)
    {
        var ministerio = await ObterParaGestaoAsync(id, apenasGestao: true, ct);
        var congregacaoId = currentUser.CongregacaoEscopo(r.CongregacaoId);
        await ValidarNomeUnicoAsync(r.Nome, congregacaoId, id, ct);

        ministerio.Atualizar(congregacaoId, r.Nome, r.Descricao, r.EhLouvor);
        await uow.CommitAsync(ct);
        return await ObterAsync(id, ct);
    }

    public async Task<Result<bool>> AlterarStatusAsync(Guid id, bool ativo, CancellationToken ct)
    {
        var ministerio = await ObterParaGestaoAsync(id, apenasGestao: true, ct);
        ministerio.AlterarStatus(ativo);
        await uow.CommitAsync(ct);
        return true;
    }

    public Task<Result<MinisterioResponse>> AdicionarFuncaoAsync(Guid id, FuncaoRequest r, CancellationToken ct) =>
        AlterarAsync(id, false, m => { m.AdicionarFuncao(r.Nome); return Task.CompletedTask; }, ct);

    public Task<Result<MinisterioResponse>> RemoverFuncaoAsync(Guid id, Guid funcaoId, CancellationToken ct) =>
        AlterarAsync(id, false, m => { m.RemoverFuncao(funcaoId); return Task.CompletedTask; }, ct);

    public Task<Result<MinisterioResponse>> AdicionarIntegranteAsync(Guid id, IntegranteRequest r, CancellationToken ct) =>
        AlterarAsync(id, false, async m =>
        {
            ValidarAlteracaoLideranca(r.EhLider);
            var membro = await membros.ObterOuFalharAsync(r.MembroId, "Membro", ct);

            if (m.CongregacaoId is not null && membro.CongregacaoId != m.CongregacaoId)
                throw new DomainException("O membro pertence a outra congregação.");

            m.AdicionarIntegrante(membro, r.FuncaoIds ?? [], r.EhLider);
            membro.Registrar(TipoEventoMembro.EntradaMinisterio, $"Entrou no ministério {m.Nome}{(r.EhLider ? " como líder" : "")}.");
        }, ct);

    public Task<Result<MinisterioResponse>> AtualizarIntegranteAsync(Guid id, Guid integranteId, AtualizarIntegranteRequest r, CancellationToken ct) =>
        AlterarAsync(id, false, m =>
        {
            var atual = m.Integrantes.FirstOrDefault(i => i.Id == integranteId && i.Ativo) ?? throw new NaoEncontradoException("Integrante");
            if (atual.EhLider != r.EhLider)
                ValidarAlteracaoLideranca(true);

            m.AtualizarIntegrante(integranteId, r.FuncaoIds ?? [], r.EhLider);
            return Task.CompletedTask;
        }, ct);

    public Task<Result<MinisterioResponse>> RemoverIntegranteAsync(Guid id, Guid integranteId, CancellationToken ct) =>
        AlterarAsync(id, false, async m =>
        {
            var atual = m.Integrantes.FirstOrDefault(i => i.Id == integranteId && i.Ativo) ?? throw new NaoEncontradoException("Integrante");
            if (atual.EhLider)
                ValidarAlteracaoLideranca(true);

            var integrante = m.RemoverIntegrante(integranteId);
            var membro = await membros.ObterOuFalharAsync(integrante.MembroId, "Membro", ct);
            membro.Registrar(TipoEventoMembro.SaidaMinisterio, $"Saiu do ministério {m.Nome}.");
        }, ct);

    public async Task<Result<List<IndisponibilidadeResponse>>> ListarIndisponibilidadesAsync(Guid membroId, CancellationToken ct)
    {
        await ObterMembroAsync(membroId, ct);
        return await queries.IndisponibilidadesAsync(membroId, FusoBrasilia.Hoje.AddDays(-30), ct);
    }

    public async Task<Result<IndisponibilidadeResponse>> RegistrarIndisponibilidadeAsync(Guid membroId, IndisponibilidadeRequest r, CancellationToken ct)
    {
        var membro = await ObterMembroAsync(membroId, ct);
        ValidarAcessoAoMembro(membroId);

        var item = new Indisponibilidade(membro.IgrejaId, membroId, r.Inicio, r.Fim, r.Motivo);
        indisponibilidades.Adicionar(item);
        await uow.CommitAsync(ct);
        return new IndisponibilidadeResponse(item.Id, membroId, item.Inicio, item.Fim, item.Motivo);
    }

    public async Task<Result<bool>> RemoverIndisponibilidadeAsync(Guid membroId, Guid id, CancellationToken ct)
    {
        await ObterMembroAsync(membroId, ct);
        ValidarAcessoAoMembro(membroId);

        var item = await indisponibilidades.ObterOuFalharAsync(id, "Indisponibilidade", ct);
        if (item.MembroId != membroId)
            throw new NaoEncontradoException("Indisponibilidade");

        indisponibilidades.Remover(item);
        await uow.CommitAsync(ct);
        return true;
    }

    // -----------------------------------------------------------------------

    private async Task<Result<MinisterioResponse>> AlterarAsync(Guid id, bool apenasGestao, Func<Ministerio, Task> alteracao, CancellationToken ct)
    {
        var ministerio = await ObterParaGestaoAsync(id, apenasGestao, ct);
        await alteracao(ministerio);
        await uow.CommitAsync(ct);
        return await ObterAsync(id, ct);
    }

    /// <summary>Gestão (admin/secretaria) altera qualquer ministério; líder só os que lidera (e não a liderança).</summary>
    private async Task<Ministerio> ObterParaGestaoAsync(Guid id, bool apenasGestao, CancellationToken ct)
    {
        var ministerio = await ministerios.ObterOuFalharAsync(id, "Ministério", ct);
        currentUser.ValidarCongregacao(ministerio.CongregacaoId);
        MinisterioAcesso.Validar(currentUser, ministerio, apenasGestao);

        // Dados e status de um ministério da igreja toda não são de uma congregação só.
        if (apenasGestao && ministerio.CongregacaoId is null && currentUser.CongregacaoId is not null)
            throw new AcessoNegadoException("Este ministério atende a igreja toda. Somente usuários com acesso à igreja toda podem alterá-lo.");

        return ministerio;
    }

    private void ValidarAlteracaoLideranca(bool alteraLideranca)
    {
        if (alteraLideranca && !currentUser.EhGestao())
            throw new AcessoNegadoException("Somente a secretaria ou a administração definem os líderes.");
    }

    /// <summary>O próprio membro (usuário vinculado), a gestão ou um líder podem registrar indisponibilidade.</summary>
    private void ValidarAcessoAoMembro(Guid membroId)
    {
        if (currentUser.EhGestao() || currentUser.EstaNoPerfil(Roles.Lider) || currentUser.MembroId == membroId)
            return;

        throw new AcessoNegadoException();
    }

    private async Task<Membro> ObterMembroAsync(Guid membroId, CancellationToken ct)
    {
        var membro = await membros.ObterOuFalharAsync(membroId, "Membro", ct);
        currentUser.ValidarCongregacao(membro.CongregacaoId);
        return membro;
    }

    private async Task ValidarNomeUnicoAsync(string nome, Guid? congregacaoId, Guid? ignorarId, CancellationToken ct)
    {
        var texto = nome?.Trim() ?? "";
        if (await ministerios.ExisteAsync(m => m.Nome == texto && m.CongregacaoId == congregacaoId && m.Id != ignorarId, ct))
            throw new ConflitoException($"Já existe o ministério '{texto}'.");
    }
}

public static class MinisterioAcesso
{
    public static void Validar(ICurrentUser user, Ministerio ministerio, bool apenasGestao = false)
    {
        if (user.EhGestao())
            return;

        if (!apenasGestao && user.EstaNoPerfil(Roles.Lider) && user.MembroId is { } membroId && ministerio.EhLiderado(membroId))
            return;

        throw new AcessoNegadoException(apenasGestao
            ? "Somente a secretaria ou a administração podem fazer esta alteração."
            : "Você só pode gerenciar os ministérios que lidera.");
    }
}
