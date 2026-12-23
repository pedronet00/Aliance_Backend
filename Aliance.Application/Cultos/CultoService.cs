using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;

namespace Aliance.Application.Cultos;

public interface ICultoService
{
    Task<Result<List<CultoResumoResponse>>> ListarAsync(FiltroCultos filtro, CancellationToken ct);
    Task<Result<CultoResponse>> ObterAsync(Guid id, CancellationToken ct);
    Task<Result<CultoResponse>> CriarAsync(CultoRequest request, CancellationToken ct);
    Task<Result<CultoResponse>> AtualizarAsync(Guid id, CultoRequest request, CancellationToken ct);
    Task<Result<CultoResponse>> DefinirResponsaveisAsync(Guid id, ResponsaveisCultoRequest request, CancellationToken ct);
    Task<Result<CultoResponse>> RegistrarRealizacaoAsync(Guid id, RealizacaoCultoRequest request, CancellationToken ct);
    Task<Result<CultoResponse>> CancelarAsync(Guid id, CancelarCultoRequest request, CancellationToken ct);
    Task<Result<CultoResponse>> ReabrirAsync(Guid id, CancellationToken ct);
    Task<Result<bool>> ExcluirAsync(Guid id, CancellationToken ct);

    Task<Result<List<CultoVisitanteResponse>>> ListarVisitantesAsync(Guid cultoId, CancellationToken ct);
    Task<Result<CultoVisitanteResponse>> RegistrarVisitanteAsync(Guid cultoId, VisitanteRequest request, CancellationToken ct);
    Task<Result<CultoVisitanteResponse>> CadastrarVisitanteAsync(Guid cultoId, Guid visitanteId, CadastrarVisitanteRequest request, CancellationToken ct);
}

public class CultoService(
    IRepository<Culto> cultos,
    IRepository<TipoCulto> tipos,
    IRepository<Local> locais,
    IRepository<Membro> membros,
    IRepository<Domain.Entities.Ministerios.Escala> escalas,
    IRepository<Domain.Entities.Financeiro.Contribuicao> contribuicoes,
    IRepository<Domain.Entities.Louvor.CultoMusica> repertorio,
    ICultoQueries queries,
    Ministerios.IEscalaAvisoService avisosEscala,
    IUnitOfWork uow,
    ICurrentUser currentUser) : ICultoService
{
    public async Task<Result<List<CultoResumoResponse>>> ListarAsync(FiltroCultos filtro, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var hoje = FusoBrasilia.Hoje;
        var de = filtro.De ?? hoje.AddDays(-7);
        var ate = filtro.Ate ?? de.AddDays(37);

        if (ate < de || ate.DayNumber - de.DayNumber > 366)
            throw new DomainException("Período inválido (máximo de um ano).");

        return await queries.CultosAsync(filtro with { CongregacaoId = currentUser.CongregacaoEscopo(filtro.CongregacaoId) }, de, ate, ct);
    }

    public async Task<Result<CultoResponse>> ObterAsync(Guid id, CancellationToken ct)
    {
        var culto = await queries.CultoAsync(id, ct) ?? throw new NaoEncontradoException("Culto");
        currentUser.ValidarCongregacao(culto.CongregacaoId);
        return culto;
    }

    public async Task<Result<CultoResponse>> CriarAsync(CultoRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var congregacaoId = currentUser.CongregacaoParaCadastro(r.CongregacaoId);
        await ValidarReferenciasAsync(congregacaoId, r.TipoCultoId, r.LocalId, ct);
        await ValidarConflitoLocalAsync(r.LocalId, r.Inicio, r.Fim, null, ct);

        var culto = new Culto(igrejaId, congregacaoId, r.TipoCultoId, r.LocalId, r.Inicio, r.Fim, r.Titulo, r.Tema, r.TextoBase);
        cultos.Adicionar(culto);
        await uow.CommitAsync(ct);
        return await ObterAsync(culto.Id, ct);
    }

    public async Task<Result<CultoResponse>> AtualizarAsync(Guid id, CultoRequest r, CancellationToken ct)
    {
        var culto = await ObterCultoAsync(id, ct);
        await ValidarReferenciasAsync(culto.CongregacaoId, r.TipoCultoId, r.LocalId, ct);
        await ValidarConflitoLocalAsync(r.LocalId, r.Inicio, r.Fim, id, ct);

        culto.Atualizar(r.TipoCultoId, r.LocalId, r.Inicio, r.Fim, r.Titulo, r.Tema, r.TextoBase);

        // Escalas vinculadas acompanham o novo horário; nas já publicadas, a equipe é avisada e confirma de novo.
        var remarcadas = new List<(Domain.Entities.Ministerios.Escala Escala, DateTime InicioAnterior)>();
        foreach (var escala in await escalas.ListarAsync(e => e.CultoId == id, ct))
        {
            var inicioAnterior = escala.Inicio;
            if (escala.Atualizar(culto, null, escala.Titulo, escala.Observacoes) && escala.Publicada && escala.Inicio > FusoBrasilia.Agora)
            {
                escala.ReabrirConfirmacoes();
                remarcadas.Add((escala, inicioAnterior));
            }
        }

        await uow.CommitAsync(ct);

        foreach (var (escala, inicioAnterior) in remarcadas)
            await avisosEscala.AvisarMudancaAsync(escala, inicioAnterior, ct);

        return await ObterAsync(id, ct);
    }

    public async Task<Result<CultoResponse>> DefinirResponsaveisAsync(Guid id, ResponsaveisCultoRequest r, CancellationToken ct)
    {
        var culto = await ObterCultoAsync(id, ct);
        var pregador = await membros.ObterOpcionalAsync(r.PregadorId, "Pregador", ct);
        var dirigente = await membros.ObterOpcionalAsync(r.DirigenteId, "Dirigente", ct);

        if (pregador is { Ativo: false } || dirigente is { Ativo: false })
            throw new DomainException("Pregador e dirigente devem ser membros ativos.");

        culto.DefinirResponsaveis(pregador, r.PregadorConvidado, dirigente);
        await uow.CommitAsync(ct);
        return await ObterAsync(id, ct);
    }

    public async Task<Result<CultoResponse>> RegistrarRealizacaoAsync(Guid id, RealizacaoCultoRequest r, CancellationToken ct)
    {
        var culto = await ObterCultoAsync(id, ct);

        if (culto.Inicio > FusoBrasilia.Agora)
            throw new DomainException("O culto ainda não começou.");

        culto.RegistrarRealizacao(r.PublicoAdultos, r.PublicoCriancas, r.Decisoes, r.Observacoes);
        await uow.CommitAsync(ct);
        return await ObterAsync(id, ct);
    }

    public async Task<Result<CultoResponse>> CancelarAsync(Guid id, CancelarCultoRequest r, CancellationToken ct)
    {
        var culto = await ObterCultoAsync(id, ct);

        if (await contribuicoes.ExisteAsync(c => c.CultoId == id && c.Status == StatusContribuicao.Confirmada, ct))
            throw new DomainException("Há contribuições lançadas neste culto. Estorne-as ou mova-as antes de cancelar.");

        culto.Cancelar(r.Motivo);
        await uow.CommitAsync(ct);

        var avisos = new List<Ministerios.AvisoEscalaResponse>();
        if (culto.Inicio > FusoBrasilia.Agora)
            foreach (var escala in await EscalasPublicadasAsync(id, ct))
                avisos.Add(await avisosEscala.AvisarCancelamentoAsync(escala, ct));

        var aviso = avisos.Count == 0 ? null : new Ministerios.AvisoEscalaResponse(avisos.Sum(a => a.Notificados),
            avisos.SelectMany(a => a.SemEmail).ToList(), avisos.Sum(a => a.FalhasEnvio), avisos.SelectMany(a => a.Falhas).ToList());

        return (await ObterAsync(id, ct)).Data! with { AvisoEscalas = aviso };
    }

    private Task<List<Domain.Entities.Ministerios.Escala>> EscalasPublicadasAsync(Guid cultoId, CancellationToken ct) =>
        escalas.ListarAsync(e => e.CultoId == cultoId && e.Status == StatusEscala.Publicada, ct);

    public async Task<Result<CultoResponse>> ReabrirAsync(Guid id, CancellationToken ct)
    {
        var culto = await ObterCultoAsync(id, ct);

        if (culto.Status == StatusCulto.Cancelado)
        {
            await ValidarConflitoLocalAsync(culto.LocalId, culto.Inicio, culto.Fim, id, ct);

            // A equipe foi avisada do cancelamento: volta a constar como não avisada, para o líder reenviar a convocação.
            if (culto.Inicio > FusoBrasilia.Agora)
                foreach (var escala in await EscalasPublicadasAsync(id, ct))
                    escala.ReabrirConfirmacoes();
        }

        culto.Reabrir();
        await uow.CommitAsync(ct);
        return await ObterAsync(id, ct);
    }

    public async Task<Result<bool>> ExcluirAsync(Guid id, CancellationToken ct)
    {
        var culto = await ObterCultoAsync(id, ct);

        if (culto.Status != StatusCulto.Agendado
            || culto.Visitantes.Count > 0
            || await escalas.ExisteAsync(e => e.CultoId == id, ct)
            || await contribuicoes.ExisteAsync(c => c.CultoId == id, ct)
            || await repertorio.ExisteAsync(m => m.CultoId == id, ct))
            throw new DomainException("Só é possível excluir cultos agendados sem escalas, repertório, visitantes ou contribuições. Cancele o culto em vez de excluir.");

        cultos.Remover(culto);
        await uow.CommitAsync(ct);
        return true;
    }

    public async Task<Result<List<CultoVisitanteResponse>>> ListarVisitantesAsync(Guid cultoId, CancellationToken ct)
    {
        await ObterCultoAsync(cultoId, ct);
        return await queries.VisitantesAsync(cultoId, ct);
    }

    public async Task<Result<CultoVisitanteResponse>> RegistrarVisitanteAsync(Guid cultoId, VisitanteRequest r, CancellationToken ct)
    {
        var culto = await ObterCultoAsync(cultoId, ct);
        var visitante = culto.RegistrarVisitante(r.Nome, r.Telefone, r.Email, r.ComoConheceu, r.Observacao);
        await uow.CommitAsync(ct);
        return Mapear(visitante);
    }

    public async Task<Result<CultoVisitanteResponse>> CadastrarVisitanteAsync(Guid cultoId, Guid visitanteId, CadastrarVisitanteRequest r, CancellationToken ct)
    {
        var culto = await ObterCultoAsync(cultoId, ct);
        var visitante = culto.Visitantes.FirstOrDefault(v => v.Id == visitanteId) ?? throw new NaoEncontradoException("Visitante");

        var membro = new Membro(culto.IgrejaId, culto.CongregacaoId, visitante.Nome, r.Sexo, r.DataNascimento, null, null, null,
            visitante.Email?.Endereco, visitante.Telefone?.Numero, null, null, null, visitante.Observacao, SituacaoMembro.Visitante);
        membro.Registrar(TipoEventoMembro.Observacao, $"Visitou o culto de {culto.Inicio:dd/MM/yyyy}.", DateOnly.FromDateTime(culto.Inicio));

        visitante.VincularCadastro(membro.Id);
        membros.Adicionar(membro);
        await uow.CommitAsync(ct);
        return Mapear(visitante);
    }

    // -----------------------------------------------------------------------

    private static CultoVisitanteResponse Mapear(CultoVisitante v) =>
        new(v.Id, v.Nome, v.Telefone?.Numero, v.Email?.Endereco, v.ComoConheceu, v.Observacao, v.MembroId);

    private async Task<Culto> ObterCultoAsync(Guid id, CancellationToken ct)
    {
        var culto = await cultos.ObterOuFalharAsync(id, "Culto", ct);
        currentUser.ValidarCongregacao(culto.CongregacaoId);
        return culto;
    }

    private async Task ValidarReferenciasAsync(Guid congregacaoId, Guid tipoCultoId, Guid localId, CancellationToken ct)
    {
        var tipo = await tipos.ObterOuFalharAsync(tipoCultoId, "Tipo de culto", ct);
        if (!tipo.Ativo)
            throw new DomainException("O tipo de culto está inativo.");

        var local = await locais.ObterOuFalharAsync(localId, "Local", ct);
        if (!local.Ativo)
            throw new DomainException("O local está inativo.");

        if (local.CongregacaoId != congregacaoId)
            throw new DomainException("O local pertence a outra congregação.");
    }

    private async Task ValidarConflitoLocalAsync(Guid localId, DateTime inicio, DateTime fim, Guid? ignorarId, CancellationToken ct)
    {
        var choque = (await cultos.ListarAsync(c => c.LocalId == localId && c.Id != ignorarId && c.Status != StatusCulto.Cancelado
            && c.Inicio < fim && c.Fim > inicio, ct)).FirstOrDefault();

        if (choque is not null)
            throw new ConflitoException($"O local já está reservado para outro culto em {choque.Inicio:dd/MM/yyyy HH:mm}–{choque.Fim:HH:mm}.");
    }
}
