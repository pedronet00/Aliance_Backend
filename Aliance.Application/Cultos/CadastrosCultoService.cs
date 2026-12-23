using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;

namespace Aliance.Application.Cultos;

/// <summary>Cadastros de apoio dos cultos: locais, tipos de culto e programação recorrente.</summary>
public interface ICadastrosCultoService
{
    Task<Result<List<LocalResponse>>> ListarLocaisAsync(Guid? congregacaoId, bool incluirInativos, CancellationToken ct);
    Task<Result<LocalResponse>> CriarLocalAsync(LocalRequest request, CancellationToken ct);
    Task<Result<LocalResponse>> AtualizarLocalAsync(Guid id, LocalRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusLocalAsync(Guid id, bool ativo, CancellationToken ct);

    Task<Result<List<TipoCultoResponse>>> ListarTiposAsync(bool incluirInativos, CancellationToken ct);
    Task<Result<TipoCultoResponse>> CriarTipoAsync(TipoCultoRequest request, CancellationToken ct);
    Task<Result<TipoCultoResponse>> AtualizarTipoAsync(Guid id, TipoCultoRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusTipoAsync(Guid id, bool ativo, CancellationToken ct);

    Task<Result<List<ProgramacaoResponse>>> ListarProgramacoesAsync(Guid? congregacaoId, bool incluirInativas, CancellationToken ct);
    Task<Result<ProgramacaoResponse>> CriarProgramacaoAsync(ProgramacaoRequest request, CancellationToken ct);
    Task<Result<ProgramacaoResponse>> AtualizarProgramacaoAsync(Guid id, ProgramacaoRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusProgramacaoAsync(Guid id, bool ativa, CancellationToken ct);
    Task<Result<GerarCultosResponse>> GerarCultosAsync(GerarCultosRequest request, CancellationToken ct);
}

public class CadastrosCultoService(
    IRepository<Local> locais,
    IRepository<TipoCulto> tipos,
    IRepository<ProgramacaoCulto> programacoes,
    IRepository<Culto> cultos,
    IRepository<Congregacao> congregacoes,
    ICultoQueries queries,
    IUnitOfWork uow,
    ICurrentUser currentUser) : ICadastrosCultoService
{
    // Locais ------------------------------------------------------------------

    public async Task<Result<List<LocalResponse>>> ListarLocaisAsync(Guid? congregacaoId, bool incluirInativos, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.LocaisAsync(currentUser.CongregacaoEscopo(congregacaoId), incluirInativos, ct);
    }

    public async Task<Result<LocalResponse>> CriarLocalAsync(LocalRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var congregacaoId = currentUser.CongregacaoParaCadastro(r.CongregacaoId);
        await congregacoes.ObterOuFalharAsync(congregacaoId, "Congregação", ct);
        await ValidarLocalUnicoAsync(congregacaoId, r.Nome, null, ct);

        var local = new Local(igrejaId, congregacaoId, r.Nome, r.Tipo, r.Capacidade, r.Endereco.ParaDominio(), r.Observacoes);
        locais.Adicionar(local);
        await uow.CommitAsync(ct);
        return await ObterLocalAsync(local.Id, ct);
    }

    public async Task<Result<LocalResponse>> AtualizarLocalAsync(Guid id, LocalRequest r, CancellationToken ct)
    {
        var local = await locais.ObterOuFalharAsync(id, "Local", ct);
        currentUser.ValidarCongregacao(local.CongregacaoId);
        await ValidarLocalUnicoAsync(local.CongregacaoId, r.Nome, id, ct);

        local.Atualizar(r.Nome, r.Tipo, r.Capacidade, r.Endereco.ParaDominio(), r.Observacoes);
        await uow.CommitAsync(ct);
        return await ObterLocalAsync(id, ct);
    }

    public async Task<Result<bool>> AlterarStatusLocalAsync(Guid id, bool ativo, CancellationToken ct)
    {
        var local = await locais.ObterOuFalharAsync(id, "Local", ct);
        currentUser.ValidarCongregacao(local.CongregacaoId);

        if (!ativo && await programacoes.ExisteAsync(p => p.LocalId == id && p.Ativa, ct))
            throw new DomainException("Há programações de culto ativas neste local. Altere-as antes de inativá-lo.");

        local.AlterarStatus(ativo);
        await uow.CommitAsync(ct);
        return true;
    }

    private async Task<LocalResponse> ObterLocalAsync(Guid id, CancellationToken ct) =>
        (await queries.LocaisAsync(null, true, ct)).First(l => l.Id == id);

    private async Task ValidarLocalUnicoAsync(Guid congregacaoId, string nome, Guid? ignorarId, CancellationToken ct)
    {
        var texto = nome?.Trim() ?? "";
        if (await locais.ExisteAsync(l => l.CongregacaoId == congregacaoId && l.Nome == texto && l.Id != ignorarId, ct))
            throw new ConflitoException($"Já existe um local chamado '{texto}' nesta congregação.");
    }

    // Tipos de culto ----------------------------------------------------------

    public async Task<Result<List<TipoCultoResponse>>> ListarTiposAsync(bool incluirInativos, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.TiposAsync(incluirInativos, ct);
    }

    public async Task<Result<TipoCultoResponse>> CriarTipoAsync(TipoCultoRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        await ValidarTipoUnicoAsync(r.Nome, null, ct);

        var tipo = new TipoCulto(igrejaId, r.Nome, r.Cor);
        tipos.Adicionar(tipo);
        await uow.CommitAsync(ct);
        return new TipoCultoResponse(tipo.Id, tipo.Nome, tipo.Cor, tipo.Ativo);
    }

    public async Task<Result<TipoCultoResponse>> AtualizarTipoAsync(Guid id, TipoCultoRequest r, CancellationToken ct)
    {
        var tipo = await tipos.ObterOuFalharAsync(id, "Tipo de culto", ct);
        await ValidarTipoUnicoAsync(r.Nome, id, ct);
        tipo.Atualizar(r.Nome, r.Cor);
        await uow.CommitAsync(ct);
        return new TipoCultoResponse(tipo.Id, tipo.Nome, tipo.Cor, tipo.Ativo);
    }

    public async Task<Result<bool>> AlterarStatusTipoAsync(Guid id, bool ativo, CancellationToken ct)
    {
        var tipo = await tipos.ObterOuFalharAsync(id, "Tipo de culto", ct);
        tipo.AlterarStatus(ativo);
        await uow.CommitAsync(ct);
        return true;
    }

    private async Task ValidarTipoUnicoAsync(string nome, Guid? ignorarId, CancellationToken ct)
    {
        var texto = nome?.Trim() ?? "";
        if (await tipos.ExisteAsync(t => t.Nome == texto && t.Id != ignorarId, ct))
            throw new ConflitoException($"O tipo de culto '{texto}' já existe.");
    }

    // Programação recorrente --------------------------------------------------

    public async Task<Result<List<ProgramacaoResponse>>> ListarProgramacoesAsync(Guid? congregacaoId, bool incluirInativas, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.ProgramacoesAsync(currentUser.CongregacaoEscopo(congregacaoId), incluirInativas, ct);
    }

    public async Task<Result<ProgramacaoResponse>> CriarProgramacaoAsync(ProgramacaoRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var congregacaoId = currentUser.CongregacaoParaCadastro(r.CongregacaoId);
        await ValidarReferenciasAsync(congregacaoId, r.TipoCultoId, r.LocalId, ct);

        var programacao = new ProgramacaoCulto(igrejaId, congregacaoId, r.TipoCultoId, r.LocalId, r.DiaSemana, r.HoraInicio, r.DuracaoMinutos, r.Titulo);
        programacoes.Adicionar(programacao);
        await uow.CommitAsync(ct);
        return await ObterProgramacaoAsync(programacao.Id, ct);
    }

    public async Task<Result<ProgramacaoResponse>> AtualizarProgramacaoAsync(Guid id, ProgramacaoRequest r, CancellationToken ct)
    {
        var programacao = await programacoes.ObterOuFalharAsync(id, "Programação", ct);
        currentUser.ValidarCongregacao(programacao.CongregacaoId);
        await ValidarReferenciasAsync(programacao.CongregacaoId, r.TipoCultoId, r.LocalId, ct);

        programacao.Atualizar(r.TipoCultoId, r.LocalId, r.DiaSemana, r.HoraInicio, r.DuracaoMinutos, r.Titulo);
        await uow.CommitAsync(ct);
        return await ObterProgramacaoAsync(id, ct);
    }

    public async Task<Result<bool>> AlterarStatusProgramacaoAsync(Guid id, bool ativa, CancellationToken ct)
    {
        var programacao = await programacoes.ObterOuFalharAsync(id, "Programação", ct);
        currentUser.ValidarCongregacao(programacao.CongregacaoId);
        programacao.AlterarStatus(ativa);
        await uow.CommitAsync(ct);
        return true;
    }

    public async Task<Result<GerarCultosResponse>> GerarCultosAsync(GerarCultosRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();

        if (r.Ate < r.De)
            throw new DomainException("A data final deve ser igual ou posterior à inicial.");

        if (r.Ate.DayNumber - r.De.DayNumber > 186)
            throw new DomainException("Gere no máximo 6 meses de cultos por vez.");

        var lista = r.ProgramacaoId is { } pid
            ? [await programacoes.ObterOuFalharAsync(pid, "Programação", ct)]
            : await programacoes.ListarAsync(p => p.Ativa, ct);

        lista = lista.Where(p => p.Ativa && (currentUser.CongregacaoId is null || p.CongregacaoId == currentUser.CongregacaoId)).ToList();

        var inicioJanela = r.De.ToDateTime(TimeOnly.MinValue);
        var fimJanela = r.Ate.ToDateTime(TimeOnly.MaxValue);
        var localIds = lista.Select(p => p.LocalId).Distinct().ToList();
        var existentes = await cultos.ListarAsync(c => localIds.Contains(c.LocalId) && c.Status != StatusCulto.Cancelado
            && c.Inicio <= fimJanela && c.Fim >= inicioJanela, ct);

        var gerados = 0;
        var jaExistentes = 0;
        var conflitos = new List<string>();

        foreach (var programacao in lista)
        {
            foreach (var dia in programacao.Ocorrencias(r.De, r.Ate))
            {
                var inicio = dia.ToDateTime(programacao.HoraInicio);
                var fim = inicio.AddMinutes(programacao.DuracaoMinutos);

                if (existentes.Any(c => c.ProgramacaoCultoId == programacao.Id && DateOnly.FromDateTime(c.Inicio) == dia))
                {
                    jaExistentes++;
                    continue;
                }

                var choque = existentes.FirstOrDefault(c => c.LocalId == programacao.LocalId && c.Inicio < fim && c.Fim > inicio);
                if (choque is not null)
                {
                    conflitos.Add($"{dia:dd/MM/yyyy} {programacao.HoraInicio:HH\\:mm}: local ocupado por outro culto ({choque.Inicio:HH\\:mm}).");
                    continue;
                }

                var culto = new Culto(igrejaId, programacao.CongregacaoId, programacao.TipoCultoId, programacao.LocalId, inicio, fim,
                    programacao.Titulo, null, null, programacao.Id);

                cultos.Adicionar(culto);
                existentes.Add(culto);
                gerados++;
            }
        }

        await uow.CommitAsync(ct);
        return new GerarCultosResponse(gerados, jaExistentes, conflitos);
    }

    private async Task<ProgramacaoResponse> ObterProgramacaoAsync(Guid id, CancellationToken ct) =>
        (await queries.ProgramacoesAsync(null, true, ct)).First(p => p.Id == id);

    private async Task ValidarReferenciasAsync(Guid congregacaoId, Guid tipoCultoId, Guid localId, CancellationToken ct)
    {
        await congregacoes.ObterOuFalharAsync(congregacaoId, "Congregação", ct);

        var tipo = await tipos.ObterOuFalharAsync(tipoCultoId, "Tipo de culto", ct);
        if (!tipo.Ativo)
            throw new DomainException("O tipo de culto está inativo.");

        var local = await locais.ObterOuFalharAsync(localId, "Local", ct);
        if (!local.Ativo)
            throw new DomainException("O local está inativo.");

        if (local.CongregacaoId != congregacaoId)
            throw new DomainException("O local pertence a outra congregação.");
    }
}
