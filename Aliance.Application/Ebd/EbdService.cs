using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Ebd;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Repositories;

namespace Aliance.Application.Ebd;

public interface IEbdService
{
    Task<Result<List<PeriodoResponse>>> ListarPeriodosAsync(CancellationToken ct);
    Task<Result<PeriodoResponse>> CriarPeriodoAsync(PeriodoRequest request, CancellationToken ct);
    Task<Result<PeriodoResponse>> AtualizarPeriodoAsync(Guid id, PeriodoRequest request, CancellationToken ct);
    Task<Result<PeriodoResponse>> AdicionarLicaoAsync(Guid periodoId, LicaoRequest request, CancellationToken ct);
    Task<Result<PeriodoResponse>> AtualizarLicaoAsync(Guid periodoId, Guid licaoId, LicaoRequest request, CancellationToken ct);
    Task<Result<bool>> ExcluirPeriodoAsync(Guid id, CancellationToken ct);
    Task<Result<PeriodoResponse>> ExcluirLicaoAsync(Guid periodoId, Guid licaoId, CancellationToken ct);

    Task<Result<List<ClasseResumoResponse>>> ListarClassesAsync(Guid? congregacaoId, bool incluirInativas, CancellationToken ct);
    Task<Result<ClasseResponse>> ObterClasseAsync(Guid id, CancellationToken ct);
    Task<Result<ClasseResponse>> CriarClasseAsync(ClasseRequest request, CancellationToken ct);
    Task<Result<ClasseResponse>> AtualizarClasseAsync(Guid id, ClasseRequest request, CancellationToken ct);
    Task<Result<bool>> AlterarStatusClasseAsync(Guid id, bool ativa, CancellationToken ct);
    Task<Result<ClasseResponse>> DefinirProfessoresAsync(Guid id, DefinirProfessoresRequest request, CancellationToken ct);
    Task<Result<ClasseResponse>> MatricularAsync(Guid id, MatricularRequest request, CancellationToken ct);
    Task<Result<ClasseResponse>> DesmatricularAsync(Guid id, Guid membroId, CancellationToken ct);

    Task<Result<AulaResponse>> RegistrarAulaAsync(RegistrarAulaRequest request, CancellationToken ct);
    Task<Result<List<AulaResumoResponse>>> ListarAulasAsync(Guid? classeId, Guid? congregacaoId, DateOnly? de, DateOnly? ate, CancellationToken ct);
    Task<Result<AulaResponse>> ObterAulaAsync(Guid id, CancellationToken ct);
    Task<Result<bool>> ExcluirAulaAsync(Guid id, CancellationToken ct);

    Task<Result<RelatorioDomingoResponse>> RelatorioDomingoAsync(DateOnly? data, Guid? congregacaoId, CancellationToken ct);
    Task<Result<List<FrequenciaAlunoResponse>>> FrequenciaAsync(Guid classeId, DateOnly? de, DateOnly? ate, CancellationToken ct);
}

public class EbdService(
    IRepository<PeriodoEbd> periodos,
    IRepository<ClasseEbd> classes,
    IRepository<AulaEbd> aulas,
    IRepository<Membro> membros,
    IRepository<Local> locais,
    IRepository<Congregacao> congregacoes,
    IEbdQueries queries,
    IUnitOfWork uow,
    ICurrentUser currentUser) : IEbdService
{
    // Períodos e lições -------------------------------------------------------

    public async Task<Result<List<PeriodoResponse>>> ListarPeriodosAsync(CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.PeriodosAsync(FusoBrasilia.Hoje, ct);
    }

    public async Task<Result<PeriodoResponse>> CriarPeriodoAsync(PeriodoRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        await ValidarSobreposicaoAsync(r.Inicio, r.Fim, null, ct);

        var periodo = new PeriodoEbd(igrejaId, r.Titulo, r.Revista, r.Tema, r.Inicio, r.Fim);
        periodos.Adicionar(periodo);
        await uow.CommitAsync(ct);
        return await ObterPeriodoAsync(periodo.Id, ct);
    }

    public async Task<Result<PeriodoResponse>> AtualizarPeriodoAsync(Guid id, PeriodoRequest r, CancellationToken ct)
    {
        var periodo = await periodos.ObterOuFalharAsync(id, "Período", ct);
        await ValidarSobreposicaoAsync(r.Inicio, r.Fim, id, ct);
        periodo.Atualizar(r.Titulo, r.Revista, r.Tema, r.Inicio, r.Fim);
        await uow.CommitAsync(ct);
        return await ObterPeriodoAsync(id, ct);
    }

    public async Task<Result<PeriodoResponse>> AdicionarLicaoAsync(Guid periodoId, LicaoRequest r, CancellationToken ct)
    {
        var periodo = await periodos.ObterOuFalharAsync(periodoId, "Período", ct);
        periodo.AdicionarLicao(r.Numero, r.Titulo, r.Data, r.TextoAureo);
        await uow.CommitAsync(ct);
        return await ObterPeriodoAsync(periodoId, ct);
    }

    public async Task<Result<PeriodoResponse>> AtualizarLicaoAsync(Guid periodoId, Guid licaoId, LicaoRequest r, CancellationToken ct)
    {
        var periodo = await periodos.ObterOuFalharAsync(periodoId, "Período", ct);
        periodo.AtualizarLicao(licaoId, r.Numero, r.Titulo, r.Data, r.TextoAureo);
        await uow.CommitAsync(ct);
        return await ObterPeriodoAsync(periodoId, ct);
    }

    public async Task<Result<bool>> ExcluirPeriodoAsync(Guid id, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var periodo = await periodos.ObterOuFalharAsync(id, "Período", ct);

        if (await aulas.ExisteAsync(a => a.LicaoEbd != null && a.LicaoEbd.PeriodoEbdId == id, ct))
            throw new DomainException("Há aulas registradas com lições deste período. Ele não pode ser excluído.");

        periodos.Remover(periodo);
        await uow.CommitAsync(ct);
        return true;
    }

    public async Task<Result<PeriodoResponse>> ExcluirLicaoAsync(Guid periodoId, Guid licaoId, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var periodo = await periodos.ObterOuFalharAsync(periodoId, "Período", ct);

        if (periodo.Licoes.All(l => l.Id != licaoId))
            throw new NaoEncontradoException("Lição");

        if (await aulas.ExisteAsync(a => a.LicaoEbdId == licaoId, ct))
            throw new DomainException("Há aulas registradas com esta lição. Ela não pode ser excluída.");

        periodo.RemoverLicao(licaoId);
        await uow.CommitAsync(ct);
        return await ObterPeriodoAsync(periodoId, ct);
    }

    private async Task<PeriodoResponse> ObterPeriodoAsync(Guid id, CancellationToken ct) =>
        (await queries.PeriodosAsync(FusoBrasilia.Hoje, ct)).First(p => p.Id == id);

    private async Task ValidarSobreposicaoAsync(DateOnly inicio, DateOnly fim, Guid? ignorarId, CancellationToken ct)
    {
        if (await periodos.ExisteAsync(p => p.Id != ignorarId && p.Inicio <= fim && p.Fim >= inicio, ct))
            throw new ConflitoException("Já existe um período da EBD que coincide com estas datas.");
    }

    // Classes -----------------------------------------------------------------

    public async Task<Result<List<ClasseResumoResponse>>> ListarClassesAsync(Guid? congregacaoId, bool incluirInativas, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.ClassesAsync(currentUser.CongregacaoEscopo(congregacaoId), incluirInativas, ct);
    }

    public async Task<Result<ClasseResponse>> ObterClasseAsync(Guid id, CancellationToken ct)
    {
        var classe = await queries.ClasseAsync(id, FusoBrasilia.Hoje, ct) ?? throw new NaoEncontradoException("Classe");
        currentUser.ValidarCongregacao(classe.CongregacaoId);
        return classe;
    }

    public async Task<Result<ClasseResponse>> CriarClasseAsync(ClasseRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var congregacaoId = currentUser.CongregacaoParaCadastro(r.CongregacaoId);
        await congregacoes.ObterOuFalharAsync(congregacaoId, "Congregação", ct);
        await ValidarLocalAsync(r.LocalId, congregacaoId, ct);
        await ValidarNomeClasseAsync(r.Nome, congregacaoId, null, ct);

        var classe = new ClasseEbd(igrejaId, congregacaoId, r.Nome, r.IdadeMinima, r.IdadeMaxima, r.LocalId);
        classes.Adicionar(classe);
        await uow.CommitAsync(ct);
        return await ObterClasseAsync(classe.Id, ct);
    }

    public async Task<Result<ClasseResponse>> AtualizarClasseAsync(Guid id, ClasseRequest r, CancellationToken ct)
    {
        var classe = await ObterClasseEntidadeAsync(id, ct);
        await ValidarLocalAsync(r.LocalId, classe.CongregacaoId, ct);
        await ValidarNomeClasseAsync(r.Nome, classe.CongregacaoId, id, ct);

        classe.Atualizar(r.Nome, r.IdadeMinima, r.IdadeMaxima, r.LocalId);
        await uow.CommitAsync(ct);
        return await ObterClasseAsync(id, ct);
    }

    public async Task<Result<bool>> AlterarStatusClasseAsync(Guid id, bool ativa, CancellationToken ct)
    {
        var classe = await ObterClasseEntidadeAsync(id, ct);
        classe.AlterarStatus(ativa);
        await uow.CommitAsync(ct);
        return true;
    }

    public async Task<Result<ClasseResponse>> DefinirProfessoresAsync(Guid id, DefinirProfessoresRequest r, CancellationToken ct)
    {
        var classe = await ObterClasseEntidadeAsync(id, ct);
        var ids = (r.MembroIds ?? []).Distinct().ToList();
        var professores = await membros.ListarAsync(m => ids.Contains(m.Id), ct);

        if (professores.Count != ids.Count)
            throw new NaoEncontradoException("Professor");

        classe.DefinirProfessores(professores);
        await uow.CommitAsync(ct);
        return await ObterClasseAsync(id, ct);
    }

    public async Task<Result<ClasseResponse>> MatricularAsync(Guid id, MatricularRequest r, CancellationToken ct)
    {
        var classe = await ObterClasseEntidadeAsync(id, ct);
        var ids = (r.MembroIds ?? []).Distinct().ToList();

        if (ids.Count == 0)
            throw new DomainException("Informe ao menos um aluno.");

        var alunos = await membros.ListarAsync(m => ids.Contains(m.Id), ct);
        if (alunos.Count != ids.Count)
            throw new NaoEncontradoException("Aluno");

        foreach (var aluno in alunos)
        {
            if (aluno.CongregacaoId != classe.CongregacaoId)
                throw new DomainException($"{aluno.Nome} pertence a outra congregação.");

            classe.Matricular(aluno, r.Data);
        }

        await uow.CommitAsync(ct);
        return await ObterClasseAsync(id, ct);
    }

    public async Task<Result<ClasseResponse>> DesmatricularAsync(Guid id, Guid membroId, CancellationToken ct)
    {
        var classe = await ObterClasseEntidadeAsync(id, ct);
        classe.Desmatricular(membroId);
        await uow.CommitAsync(ct);
        return await ObterClasseAsync(id, ct);
    }

    private async Task<ClasseEbd> ObterClasseEntidadeAsync(Guid id, CancellationToken ct)
    {
        var classe = await classes.ObterOuFalharAsync(id, "Classe", ct);
        currentUser.ValidarCongregacao(classe.CongregacaoId);
        return classe;
    }

    private async Task ValidarLocalAsync(Guid? localId, Guid congregacaoId, CancellationToken ct)
    {
        var local = await locais.ObterOpcionalAsync(localId, "Local", ct);
        if (local is not null && local.CongregacaoId != congregacaoId)
            throw new DomainException("O local pertence a outra congregação.");
    }

    private async Task ValidarNomeClasseAsync(string nome, Guid congregacaoId, Guid? ignorarId, CancellationToken ct)
    {
        var texto = nome?.Trim() ?? "";
        if (await classes.ExisteAsync(c => c.CongregacaoId == congregacaoId && c.Nome == texto && c.Id != ignorarId, ct))
            throw new ConflitoException($"Já existe a classe '{texto}' nesta congregação.");
    }

    // Aulas -------------------------------------------------------------------

    public async Task<Result<AulaResponse>> RegistrarAulaAsync(RegistrarAulaRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var classe = await ObterClasseEntidadeAsync(r.ClasseId, ct);

        // Gestão registra qualquer aula; professor (usuário vinculado ao membro) registra a da sua classe.
        if (!currentUser.EhGestao() && !(currentUser.MembroId is { } membroId && classe.Professores.Any(p => p.Id == membroId)))
            throw new AcessoNegadoException("Somente a secretaria ou os professores da classe registram a aula.");

        if (r.LicaoId is { } licaoId && !await periodos.ExisteAsync(p => p.Licoes.Any(l => l.Id == licaoId), ct))
            throw new NaoEncontradoException("Lição");

        if (r.ProfessorId is { } professorId && !await membros.ExisteAsync(m => m.Id == professorId, ct))
            throw new NaoEncontradoException("Professor");

        var aula = (await aulas.ListarAsync(a => a.ClasseEbdId == classe.Id && a.Data == r.Data, ct)).FirstOrDefault();
        if (aula is null)
        {
            aula = new AulaEbd(igrejaId, classe, r.Data);
            aulas.Adicionar(aula);
        }

        aula.Atualizar(r.LicaoId, r.ProfessorId, r.Visitantes, r.Oferta, r.Observacoes);
        aula.RegistrarChamada(classe, (r.Chamada ?? []).Select(c => (c.MembroId, c.Presente, c.TrouxeBiblia, c.TrouxeRevista)));

        await uow.CommitAsync(ct);
        return await ObterAulaAsync(aula.Id, ct);
    }

    public async Task<Result<List<AulaResumoResponse>>> ListarAulasAsync(Guid? classeId, Guid? congregacaoId, DateOnly? de, DateOnly? ate, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var fim = ate ?? FusoBrasilia.Hoje;
        var inicio = de ?? fim.AddMonths(-3);
        return await queries.AulasAsync(classeId, currentUser.CongregacaoEscopo(congregacaoId), inicio, fim, ct);
    }

    public async Task<Result<AulaResponse>> ObterAulaAsync(Guid id, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var aula = await queries.AulaAsync(id, ct) ?? throw new NaoEncontradoException("Aula");
        await ObterClasseEntidadeAsync(aula.ClasseId, ct);
        return aula;
    }

    /// <summary>Exclui a aula com a chamada e a oferta (ex.: lançada na data errada).</summary>
    public async Task<Result<bool>> ExcluirAulaAsync(Guid id, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var aula = await aulas.ObterOuFalharAsync(id, "Aula", ct);
        await ObterClasseEntidadeAsync(aula.ClasseEbdId, ct);

        aulas.Remover(aula);
        await uow.CommitAsync(ct);
        return true;
    }

    // Relatórios --------------------------------------------------------------

    public async Task<Result<RelatorioDomingoResponse>> RelatorioDomingoAsync(DateOnly? data, Guid? congregacaoId, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var hoje = FusoBrasilia.Hoje;
        var dia = data ?? hoje.AddDays(-(int)hoje.DayOfWeek); // último domingo
        return await queries.RelatorioDomingoAsync(dia, currentUser.CongregacaoEscopo(congregacaoId), ct);
    }

    public async Task<Result<List<FrequenciaAlunoResponse>>> FrequenciaAsync(Guid classeId, DateOnly? de, DateOnly? ate, CancellationToken ct)
    {
        await ObterClasseEntidadeAsync(classeId, ct);
        var fim = ate ?? FusoBrasilia.Hoje;
        var inicio = de ?? fim.AddMonths(-3);
        return await queries.FrequenciaAsync(classeId, inicio, fim, ct);
    }
}
