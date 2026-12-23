using Aliance.Domain.Common;

namespace Aliance.Domain.Entities.Ministerios;

/// <summary>Período em que o membro avisou que não pode ser escalado (viagem, trabalho...).</summary>
public class Indisponibilidade : TenantEntity
{
    public Guid MembroId { get; private set; }
    public DateOnly Inicio { get; private set; }
    public DateOnly Fim { get; private set; }
    public string? Motivo { get; private set; }

    private Indisponibilidade() { }

    public Indisponibilidade(Guid igrejaId, Guid membroId, DateOnly inicio, DateOnly fim, string? motivo) : base(igrejaId)
    {
        if (fim < inicio)
            throw new DomainException("O fim da indisponibilidade deve ser igual ou posterior ao início.");

        if (fim.DayNumber - inicio.DayNumber > 366)
            throw new DomainException("A indisponibilidade não pode passar de um ano.");

        MembroId = Guard.Id(membroId, "Membro");
        Inicio = inicio;
        Fim = fim;
        Motivo = Guard.Opcional(motivo, "Motivo", 300);
    }

    public bool Abrange(DateOnly data) => data >= Inicio && data <= Fim;
}
