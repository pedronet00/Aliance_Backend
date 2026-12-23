using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Entities.Ministerios;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;

namespace Aliance.Application.Ministerios;

public interface IEscalaService
{
    Task<Result<List<EscalaResumoResponse>>> ListarAsync(FiltroEscalas filtro, CancellationToken ct);
    Task<Result<EscalaResponse>> ObterAsync(Guid id, CancellationToken ct);
    Task<Result<EscalaResponse>> CriarAsync(CriarEscalaRequest request, CancellationToken ct);
    Task<Result<EscalaResponse>> AtualizarAsync(Guid id, AtualizarEscalaRequest request, CancellationToken ct);
    Task<Result<AvisoEscalaResponse>> ExcluirAsync(Guid id, CancellationToken ct);
    Task<Result<EscalaResponse>> AdicionarItemAsync(Guid id, EscalaItemRequest request, CancellationToken ct);
    Task<Result<EscalaResponse>> RemoverItemAsync(Guid id, Guid itemId, CancellationToken ct);
    Task<Result<AvisoEscalaResponse>> PublicarAsync(Guid id, CancellationToken ct);
    Task<Result<AvisoEscalaResponse>> ReenviarAsync(Guid id, ReenviarAvisoRequest? request, CancellationToken ct);

    Task<Result<List<EscalaDoMembroResponse>>> DoMembroAsync(Guid membroId, DateOnly? de, DateOnly? ate, CancellationToken ct);

    Task<Result<List<MinhaEscalaResponse>>> MinhasAsync(CancellationToken ct);
    Task<Result<bool>> ResponderMinhaAsync(Guid itemId, ResponderEscalaRequest request, CancellationToken ct);
}

public class EscalaService(
    IRepository<Escala> escalas,
    IRepository<EscalaItem> itens,
    IRepository<Ministerio> ministerios,
    IRepository<Membro> membros,
    IRepository<Culto> cultos,
    IRepository<Indisponibilidade> indisponibilidades,
    IMinisterioQueries queries,
    IEscalaAvisoService avisos,
    IUnitOfWork uow,
    ICurrentUser currentUser) : IEscalaService
{
    public async Task<Result<List<EscalaResumoResponse>>> ListarAsync(FiltroEscalas filtro, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var (de, ate) = Periodo(filtro.De, filtro.Ate);
        return await queries.EscalasAsync(filtro, de, ate, currentUser.CongregacaoId, ct);
    }

    public async Task<Result<List<EscalaDoMembroResponse>>> DoMembroAsync(Guid membroId, DateOnly? de, DateOnly? ate, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var membro = await membros.ObterOuFalharAsync(membroId, "Membro", ct);
        currentUser.ValidarCongregacao(membro.CongregacaoId);

        var (inicio, fim) = Periodo(de, ate);
        return await queries.EscalasDoMembroAsync(membroId, inicio, fim, currentUser.CongregacaoId, ct);
    }

    /// <summary>Padrão: hoje + 60 dias. Máximo de um ano.</summary>
    private static (DateOnly De, DateOnly Ate) Periodo(DateOnly? de, DateOnly? ate)
    {
        var inicio = de ?? FusoBrasilia.Hoje;
        var fim = ate ?? inicio.AddDays(60);

        if (fim < inicio || fim.DayNumber - inicio.DayNumber > 366)
            throw new DomainException("Período inválido (máximo de um ano).");

        return (inicio, fim);
    }

    public async Task<Result<EscalaResponse>> ObterAsync(Guid id, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var escala = await queries.EscalaAsync(id, ct) ?? throw new NaoEncontradoException("Escala");
        currentUser.ValidarCongregacao(escala.CongregacaoId);
        return escala;
    }

    private async Task<Result<EscalaResponse>> ObterComAvisoAsync(Guid id, AvisoEscalaResponse? aviso, CancellationToken ct) =>
        (await ObterAsync(id, ct)).Data! with { Aviso = aviso };

    public async Task<Result<EscalaResponse>> CriarAsync(CriarEscalaRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var ministerio = await ObterMinisterioAsync(r.MinisterioId, ct);

        if (!ministerio.Ativo)
            throw new DomainException("O ministério está inativo.");

        var culto = await ObterCultoAsync(r.CultoId, ministerio, ct);

        if (culto is not null && await escalas.ExisteAsync(e => e.MinisterioId == ministerio.Id && e.CultoId == culto.Id, ct))
            throw new ConflitoException("Este ministério já tem escala para este culto.");

        var escala = new Escala(igrejaId, ministerio.Id, culto, r.Inicio, r.Titulo, r.Observacoes);

        foreach (var item in r.Itens ?? [])
            await AdicionarItemValidadoAsync(escala, ministerio, item, ct);

        escalas.Adicionar(escala);
        await uow.CommitAsync(ct);
        return await ObterAsync(escala.Id, ct);
    }

    public async Task<Result<EscalaResponse>> AtualizarAsync(Guid id, AtualizarEscalaRequest r, CancellationToken ct)
    {
        var (escala, ministerio) = await ObterParaGestaoAsync(id, ct);
        var culto = await ObterCultoAsync(r.CultoId, ministerio, ct);

        if (culto is not null && culto.Id != escala.CultoId
            && await escalas.ExisteAsync(e => e.MinisterioId == ministerio.Id && e.CultoId == culto.Id && e.Id != id, ct))
            throw new ConflitoException("Este ministério já tem escala para este culto.");

        var inicioAnterior = escala.Inicio;
        var avisar = escala.Atualizar(culto, r.Inicio, r.Titulo, r.Observacoes) && AindaVaiAcontecer(escala);
        if (avisar)
            escala.ReabrirConfirmacoes();

        await uow.CommitAsync(ct);
        return await ObterComAvisoAsync(id, avisar ? await avisos.AvisarMudancaAsync(escala, inicioAnterior, ct) : null, ct);
    }

    public async Task<Result<AvisoEscalaResponse>> ExcluirAsync(Guid id, CancellationToken ct)
    {
        var (escala, _) = await ObterParaGestaoAsync(id, ct);

        if (escala.Publicada && escala.Inicio < FusoBrasilia.Agora)
            throw new DomainException("Escalas já realizadas ficam no histórico e não podem ser excluídas.");

        var equipe = escala.Itens.ToList();
        itens.RemoverVarios(equipe);
        escalas.Remover(escala);
        await uow.CommitAsync(ct);
        return AindaVaiAcontecer(escala) ? await avisos.AvisarSaidaAsync(escala, equipe, ct) : AvisoEscalaResponse.Vazio;
    }

    public async Task<Result<EscalaResponse>> AdicionarItemAsync(Guid id, EscalaItemRequest r, CancellationToken ct)
    {
        var (escala, ministerio) = await ObterParaGestaoAsync(id, ct);
        await ValidarCultoNaoCanceladoAsync(escala, ct);
        var item = await AdicionarItemValidadoAsync(escala, ministerio, r, ct);
        await uow.CommitAsync(ct);

        // Escala já publicada: quem entra depois é avisado na hora.
        return await ObterComAvisoAsync(id, AindaVaiAcontecer(escala) ? await avisos.ConvocarAsync(escala, [item], ct) : null, ct);
    }

    public async Task<Result<EscalaResponse>> RemoverItemAsync(Guid id, Guid itemId, CancellationToken ct)
    {
        var (escala, _) = await ObterParaGestaoAsync(id, ct);
        var item = escala.Itens.FirstOrDefault(i => i.Id == itemId) ?? throw new NaoEncontradoException("Item da escala");

        escala.RemoverItem(itemId);
        itens.Remover(item);
        await uow.CommitAsync(ct);

        return await ObterComAvisoAsync(id, AindaVaiAcontecer(escala) ? await avisos.AvisarSaidaAsync(escala, [item], ct) : null, ct);
    }

    public async Task<Result<AvisoEscalaResponse>> PublicarAsync(Guid id, CancellationToken ct)
    {
        var (escala, _) = await ObterParaGestaoAsync(id, ct);
        await ValidarCultoNaoCanceladoAsync(escala, ct);

        if (escala.Inicio < FusoBrasilia.Agora)
            throw new DomainException("Não é possível publicar uma escala de data passada.");

        var pendentes = escala.Publicar();
        await uow.CommitAsync(ct);
        return await avisos.ConvocarAsync(escala, pendentes, ct);
    }

    public async Task<Result<AvisoEscalaResponse>> ReenviarAsync(Guid id, ReenviarAvisoRequest? r, CancellationToken ct)
    {
        var (escala, _) = await ObterParaGestaoAsync(id, ct);
        await ValidarCultoNaoCanceladoAsync(escala, ct);

        if (!escala.Publicada)
            throw new DomainException("Publique a escala antes de reenviar o aviso.");

        if (escala.Inicio < FusoBrasilia.Agora)
            throw new DomainException("Esta escala já aconteceu.");

        var destino = r?.MembroId is { } membroId
            ? escala.Itens.Where(i => i.MembroId == membroId).ToList()
            : escala.Itens.Where(i => i.NotificadoEm is null).ToList();

        if (r?.MembroId is not null && destino.Count == 0)
            throw new NaoEncontradoException("Pessoa na escala");

        return await avisos.ConvocarAsync(escala, destino, ct);
    }

    public async Task<Result<List<MinhaEscalaResponse>>> MinhasAsync(CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var membroId = currentUser.MembroId ?? throw new DomainException("Seu usuário não está vinculado a um cadastro de membro.");
        return await queries.MinhasEscalasAsync(membroId, FusoBrasilia.Agora.AddHours(-6), ct);
    }

    public async Task<Result<bool>> ResponderMinhaAsync(Guid itemId, ResponderEscalaRequest r, CancellationToken ct)
    {
        var membroId = currentUser.MembroId ?? throw new DomainException("Seu usuário não está vinculado a um cadastro de membro.");
        var item = await itens.ObterOuFalharAsync(itemId, "Item da escala", ct);

        if (item.MembroId != membroId)
            throw new NaoEncontradoException("Item da escala");

        var escala = await escalas.ObterOuFalharAsync(item.EscalaId, "Escala", ct);
        EscalaResposta.Aplicar(escala, membroId, r.Confirmar, r.Motivo);
        await uow.CommitAsync(ct);
        return true;
    }

    // -----------------------------------------------------------------------

    private async Task<EscalaItem> AdicionarItemValidadoAsync(Escala escala, Ministerio ministerio, EscalaItemRequest r, CancellationToken ct)
    {
        var membro = await membros.ObterOuFalharAsync(r.MembroId, "Membro", ct);
        var funcao = ministerio.ObterFuncao(r.FuncaoId);

        if (!membro.Ativo)
            throw new DomainException($"{membro.Nome} não está ativo(a).");

        var integrante = ministerio.Integrantes.FirstOrDefault(i => i.Ativo && i.MembroId == membro.Id)
            ?? throw new DomainException($"{membro.Nome} não integra o ministério {ministerio.Nome}.");

        if (!integrante.ExerceFuncao(funcao.Id))
            throw new DomainException($"{membro.Nome} não exerce a função {funcao.Nome} neste ministério.");

        var data = escala.Data;
        if (await indisponibilidades.ExisteAsync(i => i.MembroId == membro.Id && i.Inicio <= data && i.Fim >= data, ct))
            throw new ConflitoException($"{membro.Nome} informou indisponibilidade em {data:dd/MM/yyyy}.");

        if (escala.CultoId is { } cultoId
            && await itens.ExisteAsync(i => i.MembroId == membro.Id && i.EscalaId != escala.Id && i.Escala.CultoId == cultoId, ct))
            throw new ConflitoException($"{membro.Nome} já está escalado(a) em outro ministério neste culto.");

        return escala.AdicionarItem(membro, funcao);
    }

    public static string DescricaoEvento(Escala escala, Culto? culto) =>
        culto is null ? escala.Titulo ?? "Escala" : culto.Titulo ?? culto.TipoCulto?.Nome ?? "Culto";

    private async Task<(Escala, Ministerio)> ObterParaGestaoAsync(Guid id, CancellationToken ct)
    {
        var escala = await escalas.ObterOuFalharAsync(id, "Escala", ct);
        var ministerio = await ObterMinisterioAsync(escala.MinisterioId, ct);

        // Ministério da igreja toda pode ter escala em culto de outra congregação.
        if (escala.CultoId is { } cultoId)
            currentUser.ValidarCongregacao((await cultos.ObterPorIdAsync(cultoId, ct))?.CongregacaoId);

        return (escala, ministerio);
    }

    /// <summary>Publicada e ainda por vir: alterações precisam ser avisadas à equipe.</summary>
    private static bool AindaVaiAcontecer(Escala escala) => escala.Publicada && escala.Inicio > FusoBrasilia.Agora;

    private async Task ValidarCultoNaoCanceladoAsync(Escala escala, CancellationToken ct)
    {
        if (escala.CultoId is { } cultoId && await cultos.ExisteAsync(c => c.Id == cultoId && c.Status == StatusCulto.Cancelado, ct))
            throw new DomainException("O culto desta escala foi cancelado.");
    }

    private async Task<Ministerio> ObterMinisterioAsync(Guid id, CancellationToken ct)
    {
        var ministerio = await ministerios.ObterOuFalharAsync(id, "Ministério", ct);
        currentUser.ValidarCongregacao(ministerio.CongregacaoId);
        MinisterioAcesso.Validar(currentUser, ministerio);
        return ministerio;
    }

    private async Task<Culto?> ObterCultoAsync(Guid? cultoId, Ministerio ministerio, CancellationToken ct)
    {
        var culto = await cultos.ObterOpcionalAsync(cultoId, "Culto", ct);
        currentUser.ValidarCongregacao(culto?.CongregacaoId);

        if (culto is not null && ministerio.CongregacaoId is not null && culto.CongregacaoId != ministerio.CongregacaoId)
            throw new DomainException("O culto é de outra congregação.");

        return culto;
    }
}

/// <summary>Regra de resposta à escala: vale para todas as funções da pessoa naquela escala.</summary>
public static class EscalaResposta
{
    public static void Aplicar(Escala escala, Guid membroId, bool confirmar, string? motivo)
    {
        if (!escala.Publicada)
            throw new DomainException("A escala ainda não foi publicada.");

        if (escala.Inicio < FusoBrasilia.Agora)
            throw new DomainException("Esta escala já aconteceu.");

        foreach (var item in escala.Itens.Where(i => i.MembroId == membroId))
        {
            if (confirmar) item.Confirmar(); else item.Recusar(motivo);
        }
    }
}
