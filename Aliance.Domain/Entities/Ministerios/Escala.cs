using Aliance.Domain.Common;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Enums;

namespace Aliance.Domain.Entities.Ministerios;

/// <summary>
/// Escala de um ministério para um culto (ou data avulsa, como um ensaio ou evento).
/// Em rascunho ninguém é avisado; ao publicar, cada escalado recebe e-mail com link para confirmar.
/// </summary>
public class Escala : TenantEntity
{
    public Guid MinisterioId { get; private set; }
    public Ministerio Ministerio { get; private set; } = null!;

    public Guid? CultoId { get; private set; }
    public Culto? Culto { get; private set; }

    /// <summary>Data/hora de apresentação. Com culto, acompanha o início do culto.</summary>
    public DateTime Inicio { get; private set; }

    public string? Titulo { get; private set; }
    public string? Observacoes { get; private set; }
    public StatusEscala Status { get; private set; }
    public DateTime? PublicadaEm { get; private set; }

    private readonly List<EscalaItem> _itens = [];
    public IReadOnlyCollection<EscalaItem> Itens => _itens;

    private Escala() { }

    public Escala(Guid igrejaId, Guid ministerioId, Culto? culto, DateTime? inicio, string? titulo, string? observacoes) : base(igrejaId)
    {
        MinisterioId = Guard.Id(ministerioId, "Ministério");
        Status = StatusEscala.Rascunho;
        Atualizar(culto, inicio, titulo, observacoes);
    }

    /// <summary>Atualiza a escala. Devolve verdadeiro quando mudou o culto ou o horário.</summary>
    public bool Atualizar(Culto? culto, DateTime? inicio, string? titulo, string? observacoes)
    {
        if (culto is null && inicio is null)
            throw new DomainException("Informe o culto ou a data da escala.");

        if (culto?.Status == StatusCulto.Cancelado)
            throw new DomainException("Não é possível escalar para um culto cancelado.");

        var (cultoAnterior, inicioAnterior) = (CultoId, Inicio);

        CultoId = culto?.Id;
        Inicio = DateTime.SpecifyKind(culto?.Inicio ?? inicio!.Value, DateTimeKind.Unspecified);
        Titulo = Guard.Opcional(titulo, "Título", 150);
        Observacoes = Guard.Opcional(observacoes, "Observações", 1000);

        if (culto is null && Titulo is null)
            throw new DomainException("Escalas sem culto precisam de um título (ex.: Ensaio geral).");

        return CultoId != cultoAnterior || Inicio != inicioAnterior;
    }

    /// <summary>A escala mudou de data: as respostas antigas não valem mais e todos precisam ser avisados de novo.</summary>
    public void ReabrirConfirmacoes()
    {
        foreach (var item in _itens)
            item.Reabrir();
    }

    public DateOnly Data => DateOnly.FromDateTime(Inicio);

    public EscalaItem AdicionarItem(Membro membro, FuncaoMinisterio funcao)
    {
        if (funcao.MinisterioId != MinisterioId)
            throw new DomainException("A função não pertence ao ministério desta escala.");

        if (_itens.Any(i => i.MembroId == membro.Id && i.FuncaoMinisterioId == funcao.Id))
            throw new DomainException($"{membro.Nome} já está escalado(a) como {funcao.Nome}.");

        var item = new EscalaItem(IgrejaId, Id, membro.Id, funcao.Id);
        _itens.Add(item);
        return item;
    }

    public void RemoverItem(Guid itemId)
    {
        var item = _itens.FirstOrDefault(i => i.Id == itemId) ?? throw new DomainException("Item da escala não encontrado.");
        _itens.Remove(item);
    }

    /// <summary>Publica a escala. Devolve os itens que ainda não foram avisados.</summary>
    public IReadOnlyList<EscalaItem> Publicar()
    {
        if (_itens.Count == 0)
            throw new DomainException("Adicione ao menos uma pessoa antes de publicar a escala.");

        Status = StatusEscala.Publicada;
        PublicadaEm ??= DateTime.UtcNow;
        return _itens.Where(i => i.NotificadoEm is null).ToList();
    }

    public bool Publicada => Status == StatusEscala.Publicada;
}
