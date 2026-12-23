using Aliance.Domain.Common;
using Aliance.Domain.Entities.Membresia;

namespace Aliance.Domain.Entities.Ebd;

/// <summary>Aula de uma classe num domingo: chamada, visitantes, Bíblias/revistas e oferta.</summary>
public class AulaEbd : TenantEntity
{
    public Guid ClasseEbdId { get; private set; }
    public ClasseEbd ClasseEbd { get; private set; } = null!;
    public DateOnly Data { get; private set; }
    public Guid? LicaoEbdId { get; private set; }
    public LicaoEbd? LicaoEbd { get; private set; }
    public Guid? ProfessorId { get; private set; }
    public Membro? Professor { get; private set; }
    public int Visitantes { get; private set; }
    public decimal Oferta { get; private set; }
    public string? Observacoes { get; private set; }

    private readonly List<PresencaEbd> _presencas = [];
    public IReadOnlyCollection<PresencaEbd> Presencas => _presencas;

    private AulaEbd() { }

    public AulaEbd(Guid igrejaId, ClasseEbd classe, DateOnly data) : base(igrejaId)
    {
        if (!classe.Ativa)
            throw new DomainException("A classe está inativa.");

        if (data > DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1))
            throw new DomainException("Não é possível registrar aula em data futura.");

        ClasseEbdId = classe.Id;
        Data = data;
    }

    public int Presentes => _presencas.Count(p => p.Presente);
    public int Biblias => _presencas.Count(p => p.Presente && p.TrouxeBiblia);
    public int Revistas => _presencas.Count(p => p.Presente && p.TrouxeRevista);

    public void Atualizar(Guid? licaoId, Guid? professorId, int visitantes, decimal oferta, string? observacoes)
    {
        if (oferta < 0 || decimal.Round(oferta, 2) != oferta)
            throw new DomainException("Oferta inválida.");

        LicaoEbdId = Guard.IdOpcional(licaoId);
        ProfessorId = Guard.IdOpcional(professorId);
        Visitantes = Guard.NaoNegativo(visitantes, "Visitantes") ?? 0;
        Oferta = oferta;
        Observacoes = Guard.Opcional(observacoes, "Observações", 1000);
    }

    /// <summary>Registra (ou corrige) a chamada. Entram os alunos atuais, os matriculados na data da aula e quem já estava na chamada.</summary>
    public void RegistrarChamada(ClasseEbd classe, IEnumerable<(Guid MembroId, bool Presente, bool TrouxeBiblia, bool TrouxeRevista)> chamada)
    {
        foreach (var (membroId, presente, biblia, revista) in chamada)
        {
            var presenca = _presencas.FirstOrDefault(p => p.MembroId == membroId);

            if (presenca is null && !classe.AlunoMatriculado(membroId) && !classe.AlunoMatriculadoEm(membroId, Data))
                throw new DomainException("A chamada contém aluno não matriculado na classe.");

            if (presenca is null)
                _presencas.Add(new PresencaEbd(IgrejaId, Id, membroId, presente, biblia, revista));
            else
                presenca.Atualizar(presente, biblia, revista);
        }
    }
}
