using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;
using Aliance.Domain.ValueObjects;

namespace Aliance.Application.Membresia;

public interface IMembroService
{
    Task<Result<PagedResult<MembroResumoResponse>>> ListarAsync(FiltroMembros filtro, CancellationToken ct);
    Task<Result<MembroResponse>> ObterAsync(Guid id, CancellationToken ct);
    Task<Result<MembroResponse>> CriarAsync(CriarMembroRequest request, CancellationToken ct);
    Task<Result<MembroResponse>> AtualizarDadosPessoaisAsync(Guid id, DadosPessoaisRequest request, CancellationToken ct);
    Task<Result<MembroResponse>> AtualizarDadosEclesiasticosAsync(Guid id, DadosEclesiasticosRequest request, CancellationToken ct);
    Task<Result<MembroResponse>> AlterarSituacaoAsync(Guid id, AlterarSituacaoRequest request, CancellationToken ct);
    Task<Result<MembroResponse>> AlterarStatusAsync(Guid id, AlterarStatusMembroRequest request, CancellationToken ct);
    Task<Result<MembroResponse>> TransferirCongregacaoAsync(Guid id, TransferirCongregacaoRequest request, CancellationToken ct);
    Task<Result<MembroResponse>> DefinirCargoAsync(Guid id, DefinirCargoRequest request, CancellationToken ct);
    Task<Result<MembroResponse>> DefinirDizimistaAsync(Guid id, DefinirDizimistaRequest request, CancellationToken ct);
    Task<Result<bool>> ExcluirAsync(Guid id, CancellationToken ct);

    Task<Result<List<MembroHistoricoResponse>>> HistoricoAsync(Guid id, CancellationToken ct);
    Task<Result<MembroHistoricoResponse>> RegistrarObservacaoAsync(Guid id, RegistrarObservacaoRequest request, CancellationToken ct);

    Task<Result<List<FamiliarResponse>>> FamiliaAsync(Guid id, CancellationToken ct);
    Task<Result<List<FamiliarResponse>>> AdicionarFamiliarAsync(Guid id, VinculoFamiliarRequest request, CancellationToken ct);
    Task<Result<List<FamiliarResponse>>> RemoverFamiliarAsync(Guid id, Guid parenteId, CancellationToken ct);

    Task<Result<List<AniversarianteResponse>>> AniversariantesAsync(int? mes, int? dia, Guid? congregacaoId, CancellationToken ct);

    Task<Result<List<CargoResponse>>> ListarCargosAsync(bool incluirInativos, CancellationToken ct);
    Task<Result<CargoResponse>> CriarCargoAsync(CargoRequest request, CancellationToken ct);
    Task<Result<CargoResponse>> AtualizarCargoAsync(Guid id, CargoRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusCargoAsync(Guid id, bool ativo, CancellationToken ct);
}

public class MembroService(
    IRepository<Membro> membros,
    IRepository<Congregacao> congregacoes,
    IRepository<CargoEclesiastico> cargos,
    IRepository<VinculoFamiliar> vinculos,
    IMembroQueries queries,
    IUnitOfWork uow,
    ICurrentUser currentUser) : IMembroService
{
    public async Task<Result<PagedResult<MembroResumoResponse>>> ListarAsync(FiltroMembros filtro, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.ListarAsync(filtro, currentUser.CongregacaoEscopo(filtro.CongregacaoId), FusoBrasilia.Hoje, ct);
    }

    public async Task<Result<MembroResponse>> ObterAsync(Guid id, CancellationToken ct)
    {
        var membro = await queries.ObterAsync(id, FusoBrasilia.Hoje, ct) ?? throw new NaoEncontradoException("Membro");
        currentUser.ValidarCongregacao(membro.CongregacaoId);
        return membro;
    }

    public async Task<Result<MembroResponse>> CriarAsync(CriarMembroRequest request, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var congregacao = await ObterCongregacaoAtivaAsync(currentUser.CongregacaoParaCadastro(request.CongregacaoId), ct);
        await ValidarCpfUnicoAsync(request.Cpf, null, ct);

        var membro = new Membro(igrejaId, congregacao.Id, request.Nome, request.Sexo, request.DataNascimento, request.EstadoCivil,
            request.Cpf, request.Rg, request.Email, request.Telefone, request.Endereco.ParaDominio(), request.Profissao,
            request.Naturalidade, request.Observacoes, request.Situacao);

        membro.AtualizarDadosEclesiasticos(request.DataConversao, request.DataBatismo, request.DataAdmissao, request.FormaAdmissao, request.IgrejaOrigem);

        if (request.CargoEclesiasticoId is not null)
            membro.DefinirCargo(await ObterCargoAtivoAsync(request.CargoEclesiasticoId.Value, ct));

        membro.DefinirDizimista(request.Dizimista, request.ValorReferenciaDizimo);

        membros.Adicionar(membro);
        await uow.CommitAsync(ct);
        return await ObterAsync(membro.Id, ct);
    }

    public Task<Result<MembroResponse>> AtualizarDadosPessoaisAsync(Guid id, DadosPessoaisRequest r, CancellationToken ct) =>
        AlterarAsync(id, async membro =>
        {
            await ValidarCpfUnicoAsync(r.Cpf, id, ct);
            membro.AtualizarDadosPessoais(r.Nome, r.Sexo, r.DataNascimento, r.EstadoCivil, r.Cpf, r.Rg, r.Email, r.Telefone,
                r.Endereco.ParaDominio(), r.Profissao, r.Naturalidade, r.Observacoes);
        }, ct);

    public Task<Result<MembroResponse>> AtualizarDadosEclesiasticosAsync(Guid id, DadosEclesiasticosRequest r, CancellationToken ct) =>
        AlterarAsync(id, membro =>
        {
            membro.AtualizarDadosEclesiasticos(r.DataConversao, r.DataBatismo, r.DataAdmissao, r.FormaAdmissao, r.IgrejaOrigem);
            return Task.CompletedTask;
        }, ct);

    public Task<Result<MembroResponse>> AlterarSituacaoAsync(Guid id, AlterarSituacaoRequest r, CancellationToken ct) =>
        AlterarAsync(id, membro =>
        {
            membro.AlterarSituacao(r.Situacao);
            return Task.CompletedTask;
        }, ct);

    public Task<Result<MembroResponse>> AlterarStatusAsync(Guid id, AlterarStatusMembroRequest r, CancellationToken ct) =>
        AlterarAsync(id, membro =>
        {
            membro.AlterarStatus(r.Status, r.Motivo, r.Data ?? FusoBrasilia.Hoje);
            return Task.CompletedTask;
        }, ct);

    public Task<Result<MembroResponse>> TransferirCongregacaoAsync(Guid id, TransferirCongregacaoRequest r, CancellationToken ct) =>
        AlterarAsync(id, async membro =>
        {
            // Mover para outra congregação é tarefa de quem enxerga a igreja toda.
            if (currentUser.CongregacaoId is not null)
                throw new AcessoNegadoException("Somente usuários com acesso à igreja toda podem transferir membros entre congregações.");

            var origem = await congregacoes.ObterOuFalharAsync(membro.CongregacaoId, "Congregação", ct);
            var destino = await congregacoes.ObterOuFalharAsync(r.CongregacaoId, "Congregação de destino", ct);
            membro.TransferirCongregacao(destino, origem.Nome);
        }, ct);

    public Task<Result<MembroResponse>> DefinirCargoAsync(Guid id, DefinirCargoRequest r, CancellationToken ct) =>
        AlterarAsync(id, async membro =>
        {
            var cargo = r.CargoEclesiasticoId is { } cargoId && cargoId != Guid.Empty ? await ObterCargoAtivoAsync(cargoId, ct) : null;
            membro.DefinirCargo(cargo);
        }, ct);

    public Task<Result<MembroResponse>> DefinirDizimistaAsync(Guid id, DefinirDizimistaRequest r, CancellationToken ct) =>
        AlterarAsync(id, membro =>
        {
            membro.DefinirDizimista(r.Dizimista, r.ValorReferencia);
            return Task.CompletedTask;
        }, ct);

    public async Task<Result<bool>> ExcluirAsync(Guid id, CancellationToken ct)
    {
        var membro = await ObterMembroAsync(id, ct);

        if (await queries.PossuiVinculosAsync(id, ct))
            throw new DomainException("O membro possui histórico (contribuições, escalas, ministérios, EBD, família ou usuário). Altere o status em vez de excluir.");

        membros.Remover(membro);
        await uow.CommitAsync(ct);
        return true;
    }

    public async Task<Result<List<MembroHistoricoResponse>>> HistoricoAsync(Guid id, CancellationToken ct)
    {
        await ObterMembroAsync(id, ct);
        return await queries.HistoricoAsync(id, ct);
    }

    public async Task<Result<MembroHistoricoResponse>> RegistrarObservacaoAsync(Guid id, RegistrarObservacaoRequest request, CancellationToken ct)
    {
        var membro = await ObterMembroAsync(id, ct);
        var evento = membro.Registrar(TipoEventoMembro.Observacao, request.Descricao, request.Data ?? FusoBrasilia.Hoje);
        await uow.CommitAsync(ct);
        return new MembroHistoricoResponse(evento.Id, evento.Tipo, evento.Data, evento.Descricao, evento.DataCriacao);
    }

    public async Task<Result<List<FamiliarResponse>>> FamiliaAsync(Guid id, CancellationToken ct)
    {
        await ObterMembroAsync(id, ct);
        return await queries.FamiliaAsync(id, FusoBrasilia.Hoje, ct);
    }

    public async Task<Result<List<FamiliarResponse>>> AdicionarFamiliarAsync(Guid id, VinculoFamiliarRequest request, CancellationToken ct)
    {
        var membro = await ObterMembroAsync(id, ct);
        var parente = await membros.ObterOuFalharAsync(request.ParenteId, "Parente", ct);

        if (await vinculos.ExisteAsync(v => v.MembroId == id && v.ParenteId == parente.Id, ct))
            throw new ConflitoException($"{parente.Nome} já está na família de {membro.Nome}.");

        if (request.Parentesco == Parentesco.Conjuge
            && await vinculos.ExisteAsync(v => (v.MembroId == id || v.MembroId == parente.Id) && v.Parentesco == Parentesco.Conjuge, ct))
            throw new DomainException("Um dos dois já possui cônjuge vinculado.");

        var (ida, volta) = VinculoFamiliar.Criar(membro, parente, request.Parentesco);
        vinculos.AdicionarVarios([ida, volta]);
        await uow.CommitAsync(ct);
        return await queries.FamiliaAsync(id, FusoBrasilia.Hoje, ct);
    }

    public async Task<Result<List<FamiliarResponse>>> RemoverFamiliarAsync(Guid id, Guid parenteId, CancellationToken ct)
    {
        await ObterMembroAsync(id, ct);
        var lista = await vinculos.ListarAsync(v => (v.MembroId == id && v.ParenteId == parenteId) || (v.MembroId == parenteId && v.ParenteId == id), ct);

        if (lista.Count == 0)
            throw new NaoEncontradoException("Vínculo familiar");

        vinculos.RemoverVarios(lista);
        await uow.CommitAsync(ct);
        return await queries.FamiliaAsync(id, FusoBrasilia.Hoje, ct);
    }

    public async Task<Result<List<AniversarianteResponse>>> AniversariantesAsync(int? mes, int? dia, Guid? congregacaoId, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var hoje = FusoBrasilia.Hoje;
        var m = mes ?? hoje.Month;

        if (m is < 1 or > 12 || dia is < 1 or > 31)
            throw new DomainException("Mês ou dia inválido.");

        return await queries.AniversariantesAsync(m, dia, currentUser.CongregacaoEscopo(congregacaoId), hoje.Year, ct);
    }

    // Cargos ----------------------------------------------------------------

    public async Task<Result<List<CargoResponse>>> ListarCargosAsync(bool incluirInativos, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.CargosAsync(incluirInativos, ct);
    }

    public async Task<Result<CargoResponse>> CriarCargoAsync(CargoRequest request, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        await ValidarCargoUnicoAsync(request.Nome, null, ct);

        var cargo = new CargoEclesiastico(igrejaId, request.Nome, request.Ordem);
        cargos.Adicionar(cargo);
        await uow.CommitAsync(ct);
        return new CargoResponse(cargo.Id, cargo.Nome, cargo.Ordem, cargo.Ativo, 0);
    }

    public async Task<Result<CargoResponse>> AtualizarCargoAsync(Guid id, CargoRequest request, CancellationToken ct)
    {
        var cargo = await cargos.ObterOuFalharAsync(id, "Cargo", ct);
        await ValidarCargoUnicoAsync(request.Nome, id, ct);
        cargo.Atualizar(request.Nome, request.Ordem);
        await uow.CommitAsync(ct);
        return (await queries.CargosAsync(true, ct)).First(c => c.Id == id);
    }

    public async Task<Result<bool>> AlterarStatusCargoAsync(Guid id, bool ativo, CancellationToken ct)
    {
        var cargo = await cargos.ObterOuFalharAsync(id, "Cargo", ct);
        cargo.AlterarStatus(ativo);
        await uow.CommitAsync(ct);
        return true;
    }

    // -----------------------------------------------------------------------

    private async Task<Result<MembroResponse>> AlterarAsync(Guid id, Func<Membro, Task> alteracao, CancellationToken ct)
    {
        var membro = await ObterMembroAsync(id, ct);
        await alteracao(membro);
        await uow.CommitAsync(ct);
        return await ObterAsync(id, ct);
    }

    private async Task<Membro> ObterMembroAsync(Guid id, CancellationToken ct)
    {
        var membro = await membros.ObterOuFalharAsync(id, "Membro", ct);
        currentUser.ValidarCongregacao(membro.CongregacaoId);
        return membro;
    }

    private async Task<Congregacao> ObterCongregacaoAtivaAsync(Guid id, CancellationToken ct)
    {
        var congregacao = await congregacoes.ObterOuFalharAsync(id, "Congregação", ct);
        return congregacao.Ativa ? congregacao : throw new DomainException("A congregação está inativa.");
    }

    private async Task<CargoEclesiastico> ObterCargoAtivoAsync(Guid id, CancellationToken ct)
    {
        var cargo = await cargos.ObterOuFalharAsync(id, "Cargo", ct);
        return cargo.Ativo ? cargo : throw new DomainException("O cargo está inativo.");
    }

    private async Task ValidarCpfUnicoAsync(string? cpf, Guid? ignorarId, CancellationToken ct)
    {
        var valor = Cpf.CriarOpcional(cpf);
        if (valor is not null && await membros.ExisteAsync(m => m.Cpf == valor && m.Id != ignorarId, ct))
            throw new ConflitoException("Já existe um membro com este CPF.");
    }

    private async Task ValidarCargoUnicoAsync(string nome, Guid? ignorarId, CancellationToken ct)
    {
        var texto = nome?.Trim() ?? "";
        if (await cargos.ExisteAsync(c => c.Nome == texto && c.Id != ignorarId, ct))
            throw new ConflitoException($"O cargo '{texto}' já existe.");
    }
}
