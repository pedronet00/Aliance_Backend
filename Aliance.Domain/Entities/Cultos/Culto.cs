using Aliance.Domain.Common;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Enums;

namespace Aliance.Domain.Entities.Cultos;

/// <summary>
/// Um culto específico (data/hora). Horários são "de parede" no fuso da igreja (sem conversão),
/// pois representam o horário anunciado. Depois de realizado, guarda público e observações.
/// </summary>
public class Culto : TenantEntity
{
    public Guid CongregacaoId { get; private set; }
    public Congregacao Congregacao { get; private set; } = null!;

    public Guid TipoCultoId { get; private set; }
    public TipoCulto TipoCulto { get; private set; } = null!;

    public Guid LocalId { get; private set; }
    public Local Local { get; private set; } = null!;

    public Guid? ProgramacaoCultoId { get; private set; }

    public string? Titulo { get; private set; }
    public string? Tema { get; private set; }
    public string? TextoBase { get; private set; }
    public DateTime Inicio { get; private set; }
    public DateTime Fim { get; private set; }

    public Guid? PregadorId { get; private set; }
    public Membro? Pregador { get; private set; }

    /// <summary>Pregador convidado (não membro).</summary>
    public string? PregadorConvidado { get; private set; }

    public Guid? DirigenteId { get; private set; }
    public Membro? Dirigente { get; private set; }

    public StatusCulto Status { get; private set; }
    public string? MotivoCancelamento { get; private set; }

    // Registro pós-culto
    public int? PublicoAdultos { get; private set; }
    public int? PublicoCriancas { get; private set; }
    public int? Decisoes { get; private set; }
    public string? Observacoes { get; private set; }

    private readonly List<CultoVisitante> _visitantes = [];
    public IReadOnlyCollection<CultoVisitante> Visitantes => _visitantes;

    private Culto() { }

    public Culto(Guid igrejaId, Guid congregacaoId, Guid tipoCultoId, Guid localId, DateTime inicio, DateTime fim,
        string? titulo, string? tema, string? textoBase, Guid? programacaoCultoId = null)
        : base(igrejaId)
    {
        CongregacaoId = Guard.Id(congregacaoId, "Congregação");
        ProgramacaoCultoId = Guard.IdOpcional(programacaoCultoId);
        Status = StatusCulto.Agendado;
        Atualizar(tipoCultoId, localId, inicio, fim, titulo, tema, textoBase);
    }

    public int? PublicoTotal => PublicoAdultos is null && PublicoCriancas is null ? null : (PublicoAdultos ?? 0) + (PublicoCriancas ?? 0);

    public void Atualizar(Guid tipoCultoId, Guid localId, DateTime inicio, DateTime fim, string? titulo, string? tema, string? textoBase)
    {
        if (Status == StatusCulto.Cancelado)
            throw new DomainException("Não é possível alterar um culto cancelado.");

        if (fim <= inicio)
            throw new DomainException("O término deve ser depois do início.");

        if (fim - inicio > TimeSpan.FromHours(12))
            throw new DomainException("O culto não pode durar mais de 12 horas.");

        TipoCultoId = Guard.Id(tipoCultoId, "Tipo de culto");
        LocalId = Guard.Id(localId, "Local");
        Inicio = DateTime.SpecifyKind(inicio, DateTimeKind.Unspecified);
        Fim = DateTime.SpecifyKind(fim, DateTimeKind.Unspecified);
        Titulo = Guard.Opcional(titulo, "Título", 150);
        Tema = Guard.Opcional(tema, "Tema", 200);
        TextoBase = Guard.Opcional(textoBase, "Texto base", 200);
    }

    public void DefinirResponsaveis(Membro? pregador, string? pregadorConvidado, Membro? dirigente)
    {
        if (pregador is not null && !string.IsNullOrWhiteSpace(pregadorConvidado))
            throw new DomainException("Informe o pregador membro ou o convidado, não os dois.");

        PregadorId = pregador?.Id;
        PregadorConvidado = Guard.Opcional(pregadorConvidado, "Pregador convidado", 150);
        DirigenteId = dirigente?.Id;
    }

    public void RegistrarRealizacao(int? publicoAdultos, int? publicoCriancas, int? decisoes, string? observacoes)
    {
        if (Status == StatusCulto.Cancelado)
            throw new DomainException("Não é possível registrar um culto cancelado.");

        PublicoAdultos = Guard.NaoNegativo(publicoAdultos, "Público adulto");
        PublicoCriancas = Guard.NaoNegativo(publicoCriancas, "Público infantil");
        Decisoes = Guard.NaoNegativo(decisoes, "Decisões");
        Observacoes = Guard.Opcional(observacoes, "Observações", 4000);
        Status = StatusCulto.Realizado;
    }

    public void Cancelar(string motivo)
    {
        if (Status == StatusCulto.Realizado)
            throw new DomainException("Não é possível cancelar um culto já realizado.");

        if (Status == StatusCulto.Cancelado)
            throw new DomainException("O culto já está cancelado.");

        MotivoCancelamento = Guard.Obrigatorio(motivo, "Motivo do cancelamento", 500);
        Status = StatusCulto.Cancelado;
    }

    public void Reabrir()
    {
        if (Status == StatusCulto.Agendado)
            return;

        Status = StatusCulto.Agendado;
        MotivoCancelamento = null;
    }

    public CultoVisitante RegistrarVisitante(string nome, string? telefone, string? email, string? comoConheceu, string? observacao)
    {
        if (Status == StatusCulto.Cancelado)
            throw new DomainException("Não é possível registrar visitantes em um culto cancelado.");

        var visitante = new CultoVisitante(IgrejaId, Id, nome, telefone, email, comoConheceu, observacao);
        _visitantes.Add(visitante);
        return visitante;
    }
}
