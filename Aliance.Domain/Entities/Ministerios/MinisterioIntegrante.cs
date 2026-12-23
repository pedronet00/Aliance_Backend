using Aliance.Domain.Common;
using Aliance.Domain.Entities.Membresia;

namespace Aliance.Domain.Entities.Ministerios;

/// <summary>Participação de um membro num ministério. Sair mantém o registro (histórico), só desativa.</summary>
public class MinisterioIntegrante : TenantEntity
{
    public Guid MinisterioId { get; private set; }
    public Ministerio Ministerio { get; private set; } = null!;
    public Guid MembroId { get; private set; }
    public Membro Membro { get; private set; } = null!;
    public bool EhLider { get; private set; }
    public DateOnly DataEntrada { get; private set; }
    public DateOnly? DataSaida { get; private set; }
    public bool Ativo { get; private set; }

    private readonly List<FuncaoMinisterio> _funcoes = [];
    public IReadOnlyCollection<FuncaoMinisterio> Funcoes => _funcoes;

    private MinisterioIntegrante() { }

    internal MinisterioIntegrante(Guid igrejaId, Guid ministerioId, Guid membroId, bool ehLider) : base(igrejaId)
    {
        MinisterioId = ministerioId;
        MembroId = membroId;
        EhLider = ehLider;
        DataEntrada = FusoBrasilia.Hoje;
        Ativo = true;
    }

    public bool ExerceFuncao(Guid funcaoId) => _funcoes.Any(f => f.Id == funcaoId);

    internal void DefinirFuncoes(IEnumerable<FuncaoMinisterio> funcoes)
    {
        var lista = funcoes.ToList();
        if (lista.Count == 0)
            throw new DomainException("Informe ao menos uma função do integrante.");

        _funcoes.RemoveAll(f => lista.All(n => n.Id != f.Id));
        _funcoes.AddRange(lista.Where(n => _funcoes.All(f => f.Id != n.Id)));
    }

    internal void RemoverFuncao(FuncaoMinisterio funcao) => _funcoes.Remove(funcao);

    internal void DefinirLideranca(bool ehLider) => EhLider = ehLider;

    internal void Sair()
    {
        Ativo = false;
        EhLider = false;
        DataSaida = FusoBrasilia.Hoje;
    }
}
