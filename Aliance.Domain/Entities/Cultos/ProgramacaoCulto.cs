using Aliance.Domain.Common;
using Aliance.Domain.Entities.Igrejas;

namespace Aliance.Domain.Entities.Cultos;

/// <summary>
/// Culto recorrente semanal (ex.: "domingo, 18h, Templo, Celebração"). Serve de molde para
/// gerar os cultos das próximas semanas; o culto gerado pode ser ajustado individualmente.
/// </summary>
public class ProgramacaoCulto : TenantEntity
{
    public Guid CongregacaoId { get; private set; }
    public Congregacao Congregacao { get; private set; } = null!;

    public Guid TipoCultoId { get; private set; }
    public TipoCulto TipoCulto { get; private set; } = null!;

    public Guid LocalId { get; private set; }
    public Local Local { get; private set; } = null!;

    public DayOfWeek DiaSemana { get; private set; }
    public TimeOnly HoraInicio { get; private set; }
    public int DuracaoMinutos { get; private set; }
    public string? Titulo { get; private set; }
    public bool Ativa { get; private set; }

    private ProgramacaoCulto() { }

    public ProgramacaoCulto(Guid igrejaId, Guid congregacaoId, Guid tipoCultoId, Guid localId, DayOfWeek diaSemana,
        TimeOnly horaInicio, int duracaoMinutos, string? titulo)
        : base(igrejaId)
    {
        CongregacaoId = Guard.Id(congregacaoId, "Congregação");
        Ativa = true;
        Atualizar(tipoCultoId, localId, diaSemana, horaInicio, duracaoMinutos, titulo);
    }

    public void Atualizar(Guid tipoCultoId, Guid localId, DayOfWeek diaSemana, TimeOnly horaInicio, int duracaoMinutos, string? titulo)
    {
        TipoCultoId = Guard.Id(tipoCultoId, "Tipo de culto");
        LocalId = Guard.Id(localId, "Local");
        DiaSemana = Guard.EnumValido(diaSemana, "Dia da semana");

        if (duracaoMinutos is < 15 or > 720)
            throw new DomainException("A duração deve ficar entre 15 minutos e 12 horas.");

        HoraInicio = horaInicio;
        DuracaoMinutos = duracaoMinutos;
        Titulo = Guard.Opcional(titulo, "Título", 150);
    }

    public void AlterarStatus(bool ativa) => Ativa = ativa;

    /// <summary>Datas (dentro do intervalo, inclusive) em que esta programação acontece.</summary>
    public IEnumerable<DateOnly> Ocorrencias(DateOnly de, DateOnly ate)
    {
        var primeira = de.AddDays(((int)DiaSemana - (int)de.DayOfWeek + 7) % 7);
        for (var dia = primeira; dia <= ate; dia = dia.AddDays(7))
            yield return dia;
    }
}
