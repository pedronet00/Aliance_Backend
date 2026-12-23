using Aliance.Domain.Common;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;

namespace Aliance.Domain.Entities.Ebd;

/// <summary>Classe (turma) da EBD, com professores e alunos matriculados.</summary>
public class ClasseEbd : TenantEntity
{
    public Guid CongregacaoId { get; private set; }
    public Congregacao Congregacao { get; private set; } = null!;
    public string Nome { get; private set; } = null!;
    public int? IdadeMinima { get; private set; }
    public int? IdadeMaxima { get; private set; }
    public Guid? LocalId { get; private set; }
    public Local? Local { get; private set; }
    public bool Ativa { get; private set; }

    private readonly List<Membro> _professores = [];
    public IReadOnlyCollection<Membro> Professores => _professores;

    private readonly List<MatriculaEbd> _matriculas = [];
    public IReadOnlyCollection<MatriculaEbd> Matriculas => _matriculas;

    private ClasseEbd() { }

    public ClasseEbd(Guid igrejaId, Guid congregacaoId, string nome, int? idadeMinima, int? idadeMaxima, Guid? localId) : base(igrejaId)
    {
        CongregacaoId = Guard.Id(congregacaoId, "Congregação");
        Ativa = true;
        Atualizar(nome, idadeMinima, idadeMaxima, localId);
    }

    public void Atualizar(string nome, int? idadeMinima, int? idadeMaxima, Guid? localId)
    {
        Nome = Guard.Obrigatorio(nome, "Nome da classe", 100);

        if (idadeMinima < 0 || idadeMaxima < 0 || idadeMinima > idadeMaxima)
            throw new DomainException("Faixa etária inválida.");

        IdadeMinima = idadeMinima;
        IdadeMaxima = idadeMaxima;
        LocalId = Guard.IdOpcional(localId);
    }

    public void AlterarStatus(bool ativa) => Ativa = ativa;

    public void DefinirProfessores(IEnumerable<Membro> professores)
    {
        var lista = professores.DistinctBy(p => p.Id).ToList();

        if (lista.Any(p => !p.Ativo))
            throw new DomainException("Somente membros ativos podem ser professores.");

        _professores.RemoveAll(p => lista.All(n => n.Id != p.Id));
        _professores.AddRange(lista.Where(n => _professores.All(p => p.Id != n.Id)));
    }

    /// <param name="data">Início da matrícula (padrão: hoje). Pode ser retroativa, para lançar chamadas antigas.</param>
    public MatriculaEbd Matricular(Membro aluno, DateOnly? data = null)
    {
        var inicio = data ?? FusoBrasilia.Hoje;

        if (inicio > FusoBrasilia.Hoje)
            throw new DomainException("A data da matrícula não pode ser futura.");

        if (aluno.Status is not Enums.StatusMembro.Ativo)
            throw new DomainException($"{aluno.Nome} não está ativo(a).");

        if (_matriculas.Any(m => m.Ativa && m.MembroId == aluno.Id))
            throw new DomainException($"{aluno.Nome} já está matriculado(a) nesta classe.");

        if (_matriculas.Any(m => m.MembroId == aluno.Id && m.DataSaida > inicio))
            throw new DomainException($"{aluno.Nome} já esteve matriculado(a) nesta classe nesse período. Informe uma data a partir da última saída.");

        var matricula = new MatriculaEbd(IgrejaId, Id, aluno.Id, inicio);
        _matriculas.Add(matricula);
        return matricula;
    }

    public void Desmatricular(Guid membroId)
    {
        var matricula = _matriculas.FirstOrDefault(m => m.Ativa && m.MembroId == membroId)
            ?? throw new DomainException("Aluno não matriculado nesta classe.");

        matricula.Encerrar();
    }

    public bool AlunoMatriculado(Guid membroId) => _matriculas.Any(m => m.Ativa && m.MembroId == membroId);

    public bool AlunoMatriculadoEm(Guid membroId, DateOnly data) => _matriculas.Any(m => m.MembroId == membroId && m.VigenteEm(data));
}
