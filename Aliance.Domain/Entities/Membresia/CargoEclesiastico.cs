using Aliance.Domain.Common;

namespace Aliance.Domain.Entities.Membresia;

/// <summary>Cargo/ofício eclesiástico (Pastor, Presbítero, Diácono, Obreiro...). Cadastro por igreja.</summary>
public class CargoEclesiastico : TenantEntity
{
    public string Nome { get; private set; } = null!;

    /// <summary>Ordem de exibição/hierarquia (menor = mais alto).</summary>
    public int Ordem { get; private set; }

    public bool Ativo { get; private set; }

    private CargoEclesiastico() { }

    public CargoEclesiastico(Guid igrejaId, string nome, int ordem) : base(igrejaId)
    {
        Ativo = true;
        Atualizar(nome, ordem);
    }

    public void Atualizar(string nome, int ordem)
    {
        Nome = Guard.Obrigatorio(nome, "Nome do cargo", 80);
        Ordem = ordem;
    }

    public void AlterarStatus(bool ativo) => Ativo = ativo;
}
