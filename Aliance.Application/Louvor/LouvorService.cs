using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Constants;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Louvor;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Entities.Ministerios;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;

namespace Aliance.Application.Louvor;

public interface ILouvorService
{
    Task<Result<PagedResult<MusicaResumoResponse>>> ListarAsync(FiltroMusicas filtro, CancellationToken ct);
    Task<Result<MusicaResponse>> ObterAsync(Guid id, CancellationToken ct);
    Task<Result<MusicaResponse>> CriarAsync(MusicaRequest request, CancellationToken ct);
    Task<Result<MusicaResponse>> AtualizarAsync(Guid id, MusicaRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusAsync(Guid id, bool ativa, CancellationToken ct);
    Task<Result<List<string>>> TagsAsync(bool incluirInativas, CancellationToken ct);
    Task<Result<List<MaisTocadaResponse>>> MaisTocadasAsync(DateOnly? de, DateOnly? ate, int? top, CancellationToken ct);

    Task<Result<RepertorioResponse>> ObterRepertorioAsync(Guid cultoId, CancellationToken ct);
    Task<Result<RepertorioResponse>> DefinirRepertorioAsync(Guid cultoId, DefinirRepertorioRequest request, CancellationToken ct);
}

public class LouvorService(
    IRepository<Musica> musicas,
    IRepository<CultoMusica> repertorio,
    IRepository<Culto> cultos,
    IRepository<Membro> membros,
    IRepository<Ministerio> ministerios,
    ILouvorQueries queries,
    IUnitOfWork uow,
    ICurrentUser currentUser) : ILouvorService
{
    /// <summary>Música repetida dentro deste intervalo gera alerta no repertório.</summary>
    private const int DiasAlertaRepeticao = 21;

    public async Task<Result<PagedResult<MusicaResumoResponse>>> ListarAsync(FiltroMusicas filtro, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.MusicasAsync(filtro, ct);
    }

    public async Task<Result<MusicaResponse>> ObterAsync(Guid id, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.MusicaAsync(id, ct) ?? throw new NaoEncontradoException("Música");
    }

    public async Task<Result<MusicaResponse>> CriarAsync(MusicaRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        await ValidarPermissaoAsync(ct);
        await ValidarDuplicidadeAsync(r.Titulo, r.Artista, null, ct);

        var musica = new Musica(igrejaId, r.Titulo, r.Artista, r.TomOriginal, r.Bpm, r.LinkVideo, r.LinkAudio, r.LinkCifra, r.Letra, r.Cifra, r.Tags);
        musicas.Adicionar(musica);
        await uow.CommitAsync(ct);
        return await ObterAsync(musica.Id, ct);
    }

    public async Task<Result<MusicaResponse>> AtualizarAsync(Guid id, MusicaRequest r, CancellationToken ct)
    {
        await ValidarPermissaoAsync(ct);
        var musica = await musicas.ObterOuFalharAsync(id, "Música", ct);
        await ValidarDuplicidadeAsync(r.Titulo, r.Artista, id, ct);

        musica.Atualizar(r.Titulo, r.Artista, r.TomOriginal, r.Bpm, r.LinkVideo, r.LinkAudio, r.LinkCifra, r.Letra, r.Cifra, r.Tags);
        await uow.CommitAsync(ct);
        return await ObterAsync(id, ct);
    }

    public async Task<Result<bool>> AlterarStatusAsync(Guid id, bool ativa, CancellationToken ct)
    {
        await ValidarPermissaoAsync(ct);
        var musica = await musicas.ObterOuFalharAsync(id, "Música", ct);
        musica.AlterarStatus(ativa);
        await uow.CommitAsync(ct);
        return true;
    }

    public async Task<Result<List<string>>> TagsAsync(bool incluirInativas, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.TagsAsync(incluirInativas, ct);
    }

    public async Task<Result<List<MaisTocadaResponse>>> MaisTocadasAsync(DateOnly? de, DateOnly? ate, int? top, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var fim = ate ?? FusoBrasilia.Hoje;
        var inicio = de ?? fim.AddMonths(-3);
        return await queries.MaisTocadasAsync(inicio, fim, Math.Clamp(top ?? 20, 1, 100), ct);
    }

    public async Task<Result<RepertorioResponse>> ObterRepertorioAsync(Guid cultoId, CancellationToken ct)
    {
        var culto = await cultos.ObterOuFalharAsync(cultoId, "Culto", ct);
        currentUser.ValidarCongregacao(culto.CongregacaoId);
        return await MontarRepertorioAsync(culto, ct);
    }

    /// <summary>Substitui o repertório do culto pela lista informada, na ordem enviada.</summary>
    public async Task<Result<RepertorioResponse>> DefinirRepertorioAsync(Guid cultoId, DefinirRepertorioRequest r, CancellationToken ct)
    {
        await ValidarPermissaoAsync(ct);
        var culto = await cultos.ObterOuFalharAsync(cultoId, "Culto", ct);
        currentUser.ValidarCongregacao(culto.CongregacaoId);

        if (culto.Status == StatusCulto.Cancelado)
            throw new DomainException("Não é possível montar repertório de um culto cancelado.");

        var lista = r.Musicas ?? [];
        if (lista.Count > 40)
            throw new DomainException("O repertório pode ter no máximo 40 músicas.");

        var ids = lista.Select(m => m.MusicaId).Distinct().ToList();
        var encontradas = (await musicas.ListarAsync(m => ids.Contains(m.Id), ct)).ToDictionary(m => m.Id);
        var faltando = ids.Where(id => !encontradas.ContainsKey(id)).ToList();
        if (faltando.Count > 0)
            throw new NaoEncontradoException("Música");

        var ministrantes = lista.Where(m => m.MinistranteId is not null).Select(m => m.MinistranteId!.Value).Distinct().ToList();
        if (ministrantes.Count > 0 && (await membros.ListarAsync(m => ministrantes.Contains(m.Id), ct)).Count != ministrantes.Count)
            throw new NaoEncontradoException("Ministrante");

        var atuais = await repertorio.ListarAsync(m => m.CultoId == cultoId, ct);
        var jaNoRepertorio = atuais.Select(m => m.MusicaId).ToHashSet();

        repertorio.RemoverVarios(atuais);
        repertorio.AdicionarVarios(lista.Select((item, i) =>
            new CultoMusica(culto.IgrejaId, cultoId, encontradas[item.MusicaId], i + 1, item.Tom, item.MinistranteId, item.Observacao,
                jaNoRepertorio.Contains(item.MusicaId))).ToList());

        await uow.CommitAsync(ct);
        return await MontarRepertorioAsync(culto, ct);
    }

    private async Task<RepertorioResponse> MontarRepertorioAsync(Culto culto, CancellationToken ct)
    {
        var lista = await queries.RepertorioAsync(culto.Id, ct);
        var unicas = lista.DistinctBy(m => m.MusicaId).ToList();
        var ultimas = await queries.UltimasExecucoesAsync(unicas.Select(m => m.MusicaId).ToList(), culto.Id, culto.Inicio, ct);
        var agora = FusoBrasilia.Agora;
        var alertas = new List<string>();

        foreach (var musica in unicas)
        {
            if (!ultimas.TryGetValue(musica.MusicaId, out var data))
                continue;

            var dias = (culto.Inicio.Date - data.Date).Days;
            if (dias > DiasAlertaRepeticao)
                continue;

            var situacao = data <= agora ? "foi tocada" : "está programada";
            var quando = dias == 0 ? "em outro culto do mesmo dia" : $"em {data:dd/MM}, {dias} dia(s) antes deste culto";
            alertas.Add($"'{musica.Titulo}' {situacao} {quando}.");
        }

        if (unicas.Count != lista.Count)
            alertas.Add("Há músicas repetidas neste repertório.");

        return new RepertorioResponse(culto.Id, lista, alertas);
    }

    /// <summary>Repertório: gestão ou líder de algum ministério de louvor.</summary>
    private async Task ValidarPermissaoAsync(CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        if (currentUser.EhGestao())
            return;

        if (currentUser.EstaNoPerfil(Roles.Lider) && currentUser.MembroId is { } membroId
            && await ministerios.ExisteAsync(m => m.EhLouvor && m.Ativo && m.Integrantes.Any(i => i.Ativo && i.EhLider && i.MembroId == membroId), ct))
            return;

        throw new AcessoNegadoException("Somente a secretaria ou líderes de louvor gerenciam o repertório.");
    }

    private async Task ValidarDuplicidadeAsync(string titulo, string? artista, Guid? ignorarId, CancellationToken ct)
    {
        var t = titulo?.Trim() ?? "";
        var a = string.IsNullOrWhiteSpace(artista) ? null : artista.Trim();
        if (await musicas.ExisteAsync(m => m.Titulo == t && m.Artista == a && m.Id != ignorarId, ct))
            throw new ConflitoException($"A música '{t}' já está no repertório.");
    }
}
