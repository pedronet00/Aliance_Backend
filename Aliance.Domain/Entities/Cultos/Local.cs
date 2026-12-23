using Aliance.Domain.Common;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Enums;
using Aliance.Domain.ValueObjects;

namespace Aliance.Domain.Entities.Cultos;

/// <summary>Local onde acontecem cultos e aulas (templo, salão, sala de EBD, local externo).</summary>
public class Local : TenantEntity
{
    public Guid CongregacaoId { get; private set; }
    public Congregacao Congregacao { get; private set; } = null!;

    public string Nome { get; private set; } = null!;
    public TipoLocal Tipo { get; private set; }
    public int? Capacidade { get; private set; }

    /// <summary>Endereço próprio (para locais externos). Sem endereço, vale o da congregação.</summary>
    public Endereco? Endereco { get; private set; }

    public string? Observacoes { get; private set; }
    public bool Ativo { get; private set; }

    private Local() { }

    public Local(Guid igrejaId, Guid congregacaoId, string nome, TipoLocal tipo, int? capacidade, Endereco? endereco, string? observacoes)
        : base(igrejaId)
    {
        CongregacaoId = Guard.Id(congregacaoId, "Congregação");
        Ativo = true;
        Atualizar(nome, tipo, capacidade, endereco, observacoes);
    }

    public void Atualizar(string nome, TipoLocal tipo, int? capacidade, Endereco? endereco, string? observacoes)
    {
        Nome = Guard.Obrigatorio(nome, "Nome do local", 120);
        Tipo = Guard.EnumValido(tipo, "Tipo de local");
        Capacidade = capacidade is <= 0 ? throw new DomainException("A capacidade deve ser maior que zero.") : capacidade;

        if (tipo == TipoLocal.Externo && endereco is null)
            throw new DomainException("Informe o endereço do local externo.");

        Endereco = endereco;
        Observacoes = Guard.Opcional(observacoes, "Observações", 500);
    }

    public void AlterarStatus(bool ativo) => Ativo = ativo;
}
