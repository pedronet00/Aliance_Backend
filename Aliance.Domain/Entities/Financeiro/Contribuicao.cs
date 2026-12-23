using Aliance.Domain.Common;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Enums;

namespace Aliance.Domain.Entities.Financeiro;

/// <summary>
/// Entrada financeira: dízimo, oferta, missões etc. Pode ser de um membro, de um contribuinte
/// identificado só pelo nome (avulso/visitante) ou anônima. Não é excluída: é estornada.
/// </summary>
public class Contribuicao : TenantEntity
{
    /// <summary>Número sequencial por igreja, impresso no recibo.</summary>
    public int Numero { get; private set; }

    public Guid CongregacaoId { get; private set; }
    public Congregacao Congregacao { get; private set; } = null!;

    public Guid? MembroId { get; private set; }
    public Membro? Membro { get; private set; }

    /// <summary>Nome livre de quem contribuiu quando não é membro cadastrado. Nulo + sem membro = anônima.</summary>
    public string? NomeContribuinte { get; private set; }

    public TipoContribuicao Tipo { get; private set; }
    public decimal Valor { get; private set; }
    public DateOnly Data { get; private set; }

    /// <summary>Mês de referência do dízimo (sempre dia 1). Obrigatório para dízimo.</summary>
    public DateOnly? Competencia { get; private set; }

    public FormaPagamento FormaPagamento { get; private set; }

    public Guid? CultoId { get; private set; }
    public Culto? Culto { get; private set; }

    public string? Descricao { get; private set; }

    public StatusContribuicao Status { get; private set; }
    public DateTime? EstornadaEm { get; private set; }
    public string? MotivoEstorno { get; private set; }

    private Contribuicao() { }

    public Contribuicao(Guid igrejaId, int numero, Guid congregacaoId, Membro? membro, string? nomeContribuinte, TipoContribuicao tipo,
        decimal valor, DateOnly data, DateOnly? competencia, FormaPagamento formaPagamento, Guid? cultoId, string? descricao)
        : base(igrejaId)
    {
        if (numero <= 0)
            throw new DomainException("Número da contribuição inválido.");

        Numero = numero;
        CongregacaoId = Guard.Id(congregacaoId, "Congregação");
        Tipo = Guard.EnumValido(tipo, "Tipo de contribuição");
        FormaPagamento = Guard.EnumValido(formaPagamento, "Forma de pagamento");

        if (valor <= 0)
            throw new DomainException("O valor deve ser maior que zero.");

        if (decimal.Round(valor, 2) != valor)
            throw new DomainException("O valor deve ter no máximo 2 casas decimais.");

        if (data > DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1))
            throw new DomainException("A data da contribuição não pode ser futura.");

        if (membro is not null && membro.IgrejaId != igrejaId)
            throw new DomainException("Membro não encontrado.");

        if (tipo == TipoContribuicao.Dizimo)
        {
            if (membro is null)
                throw new DomainException("O dízimo deve estar vinculado a um membro.");

            competencia ??= new DateOnly(data.Year, data.Month, 1);
        }

        MembroId = membro?.Id;
        NomeContribuinte = membro is null ? Guard.Opcional(nomeContribuinte, "Nome do contribuinte", 200) : null;
        Valor = valor;
        Data = data;
        Competencia = competencia is { } c ? new DateOnly(c.Year, c.Month, 1) : null;
        CultoId = Guard.IdOpcional(cultoId);
        Descricao = Guard.Opcional(descricao, "Descrição", 500);
        Status = StatusContribuicao.Confirmada;
    }

    public bool Anonima => MembroId is null && NomeContribuinte is null;

    public void Estornar(string motivo)
    {
        if (Status == StatusContribuicao.Estornada)
            throw new DomainException("Esta contribuição já foi estornada.");

        MotivoEstorno = Guard.Obrigatorio(motivo, "Motivo do estorno", 500);
        Status = StatusContribuicao.Estornada;
        EstornadaEm = DateTime.UtcNow;
    }
}
