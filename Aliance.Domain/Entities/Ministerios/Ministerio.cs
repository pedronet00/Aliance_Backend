using Aliance.Domain.Common;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;

namespace Aliance.Domain.Entities.Ministerios;

/// <summary>
/// Ministério/departamento (Louvor, Mídia, Recepção, Infantil...). Tem funções (Vocal, Teclado, Projeção...)
/// e integrantes, cada um com as funções que exerce. Sem congregação = atende a igreja toda.
/// </summary>
public class Ministerio : TenantEntity
{
    public Guid? CongregacaoId { get; private set; }
    public Congregacao? Congregacao { get; private set; }

    public string Nome { get; private set; } = null!;
    public string? Descricao { get; private set; }

    /// <summary>Ministério de louvor: suas escalas podem ter repertório (setlist).</summary>
    public bool EhLouvor { get; private set; }

    public bool Ativo { get; private set; }

    private readonly List<FuncaoMinisterio> _funcoes = [];
    public IReadOnlyCollection<FuncaoMinisterio> Funcoes => _funcoes;

    private readonly List<MinisterioIntegrante> _integrantes = [];
    public IReadOnlyCollection<MinisterioIntegrante> Integrantes => _integrantes;

    private Ministerio() { }

    public Ministerio(Guid igrejaId, Guid? congregacaoId, string nome, string? descricao, bool ehLouvor) : base(igrejaId)
    {
        Ativo = true;
        Atualizar(congregacaoId, nome, descricao, ehLouvor);
    }

    public void Atualizar(Guid? congregacaoId, string nome, string? descricao, bool ehLouvor)
    {
        CongregacaoId = Guard.IdOpcional(congregacaoId);
        Nome = Guard.Obrigatorio(nome, "Nome do ministério", 100);
        Descricao = Guard.Opcional(descricao, "Descrição", 500);
        EhLouvor = ehLouvor;
    }

    public void AlterarStatus(bool ativo) => Ativo = ativo;

    public FuncaoMinisterio AdicionarFuncao(string nome)
    {
        var texto = Guard.Obrigatorio(nome, "Nome da função", 80);

        if (_funcoes.Any(f => f.Ativa && f.Nome.Equals(texto, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"A função '{texto}' já existe neste ministério.");

        var funcao = new FuncaoMinisterio(IgrejaId, Id, texto);
        _funcoes.Add(funcao);
        return funcao;
    }

    public void RemoverFuncao(Guid funcaoId)
    {
        var funcao = ObterFuncao(funcaoId);
        funcao.Desativar();

        foreach (var integrante in _integrantes)
            integrante.RemoverFuncao(funcao);
    }

    public MinisterioIntegrante AdicionarIntegrante(Membro membro, IEnumerable<Guid> funcaoIds, bool ehLider)
    {
        if (membro.IgrejaId != IgrejaId)
            throw new DomainException("Membro não encontrado.");

        if (!membro.Ativo)
            throw new DomainException("Somente membros ativos podem integrar um ministério.");

        if (_integrantes.Any(i => i.Ativo && i.MembroId == membro.Id))
            throw new DomainException($"{membro.Nome} já integra este ministério.");

        var integrante = new MinisterioIntegrante(IgrejaId, Id, membro.Id, ehLider);
        integrante.DefinirFuncoes(funcaoIds.Distinct().Select(ObterFuncao));
        _integrantes.Add(integrante);
        return integrante;
    }

    public MinisterioIntegrante AtualizarIntegrante(Guid integranteId, IEnumerable<Guid> funcaoIds, bool ehLider)
    {
        var integrante = ObterIntegrante(integranteId);
        integrante.DefinirFuncoes(funcaoIds.Distinct().Select(ObterFuncao));
        integrante.DefinirLideranca(ehLider);
        return integrante;
    }

    public MinisterioIntegrante RemoverIntegrante(Guid integranteId)
    {
        var integrante = ObterIntegrante(integranteId);
        integrante.Sair();
        return integrante;
    }

    public bool EhLiderado(Guid membroId) => _integrantes.Any(i => i.Ativo && i.EhLider && i.MembroId == membroId);

    public FuncaoMinisterio ObterFuncao(Guid funcaoId) =>
        _funcoes.FirstOrDefault(f => f.Id == funcaoId && f.Ativa)
        ?? throw new DomainException("Função não encontrada neste ministério.");

    private MinisterioIntegrante ObterIntegrante(Guid integranteId) =>
        _integrantes.FirstOrDefault(i => i.Id == integranteId && i.Ativo)
        ?? throw new DomainException("Integrante não encontrado neste ministério.");
}
