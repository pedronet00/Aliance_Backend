using Aliance.Domain.Common;

namespace Aliance.Domain.Entities.Ebd;

/// <summary>Período letivo da EBD (normalmente um trimestre), com revista, tema e lições.</summary>
public class PeriodoEbd : TenantEntity
{
    public string Titulo { get; private set; } = null!;
    public string? Revista { get; private set; }
    public string? Tema { get; private set; }
    public DateOnly Inicio { get; private set; }
    public DateOnly Fim { get; private set; }

    private readonly List<LicaoEbd> _licoes = [];
    public IReadOnlyCollection<LicaoEbd> Licoes => _licoes;

    private PeriodoEbd() { }

    public PeriodoEbd(Guid igrejaId, string titulo, string? revista, string? tema, DateOnly inicio, DateOnly fim) : base(igrejaId)
    {
        Atualizar(titulo, revista, tema, inicio, fim);
    }

    public void Atualizar(string titulo, string? revista, string? tema, DateOnly inicio, DateOnly fim)
    {
        if (fim <= inicio)
            throw new DomainException("O fim do período deve ser depois do início.");

        if (_licoes.Any(l => l.Data is { } d && (d < inicio || d > fim)))
            throw new DomainException("Há lições com data fora do novo período.");

        Titulo = Guard.Obrigatorio(titulo, "Título", 120);
        Revista = Guard.Opcional(revista, "Revista", 150);
        Tema = Guard.Opcional(tema, "Tema", 200);
        Inicio = inicio;
        Fim = fim;
    }

    public LicaoEbd AdicionarLicao(int numero, string titulo, DateOnly? data, string? textoAureo)
    {
        if (_licoes.Any(l => l.Numero == numero))
            throw new DomainException($"Já existe a lição {numero} neste período.");

        ValidarData(data);
        var licao = new LicaoEbd(IgrejaId, Id, numero, titulo, data, textoAureo);
        _licoes.Add(licao);
        return licao;
    }

    public LicaoEbd AtualizarLicao(Guid licaoId, int numero, string titulo, DateOnly? data, string? textoAureo)
    {
        var licao = _licoes.FirstOrDefault(l => l.Id == licaoId) ?? throw new DomainException("Lição não encontrada.");

        if (_licoes.Any(l => l.Id != licaoId && l.Numero == numero))
            throw new DomainException($"Já existe a lição {numero} neste período.");

        ValidarData(data);
        licao.Atualizar(numero, titulo, data, textoAureo);
        return licao;
    }

    public void RemoverLicao(Guid licaoId)
    {
        var licao = _licoes.FirstOrDefault(l => l.Id == licaoId) ?? throw new DomainException("Lição não encontrada.");
        _licoes.Remove(licao);
    }

    private void ValidarData(DateOnly? data)
    {
        if (data is { } d && (d < Inicio || d > Fim))
            throw new DomainException("A data da lição deve estar dentro do período.");
    }
}
