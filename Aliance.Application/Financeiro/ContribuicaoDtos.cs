using Aliance.Application.Common;
using Aliance.Domain.Enums;

namespace Aliance.Application.Financeiro;

/// <param name="MembroId">Membro contribuinte. Sem membro: informe NomeContribuinte (avulso) ou deixe ambos vazios (anônima).</param>
/// <param name="Competencia">Mês de referência do dízimo (qualquer dia do mês). Padrão: mês da data.</param>
/// <param name="EnviarRecibo">Envia o recibo por e-mail ao membro (se ele tiver e-mail).</param>
public sealed record RegistrarContribuicaoRequest(
    Guid? CongregacaoId,
    Guid? MembroId,
    string? NomeContribuinte,
    TipoContribuicao Tipo,
    decimal Valor,
    DateOnly? Data,
    DateOnly? Competencia,
    FormaPagamento FormaPagamento,
    Guid? CultoId,
    string? Descricao,
    bool EnviarRecibo);

public sealed record EstornarContribuicaoRequest(string Motivo);

public sealed record FiltroContribuicoes : Paginacao
{
    public DateOnly? De { get; init; }
    public DateOnly? Ate { get; init; }
    public TipoContribuicao? Tipo { get; init; }
    public Guid? MembroId { get; init; }
    public Guid? CongregacaoId { get; init; }
    public FormaPagamento? FormaPagamento { get; init; }
    public StatusContribuicao? Status { get; init; }
    public Guid? CultoId { get; init; }

    /// <summary>Busca por nome do membro/contribuinte ou número do recibo.</summary>
    public string? Busca { get; init; }
}

public sealed record ContribuicaoResponse(
    Guid Id,
    int Numero,
    Guid CongregacaoId,
    string CongregacaoNome,
    Guid? MembroId,
    string? MembroNome,
    string? NomeContribuinte,
    bool Anonima,
    TipoContribuicao Tipo,
    decimal Valor,
    DateOnly Data,
    DateOnly? Competencia,
    FormaPagamento FormaPagamento,
    Guid? CultoId,
    string? CultoDescricao,
    string? Descricao,
    StatusContribuicao Status,
    DateTime? EstornadaEm,
    string? MotivoEstorno,
    DateTime DataCriacao);

public sealed record ListaContribuicoesResponse(PagedResult<ContribuicaoResponse> Pagina, decimal TotalConfirmadoNoFiltro);

public sealed record TotalPorChave<T>(T Chave, decimal Total, int Quantidade);

public sealed record ResumoFinanceiroResponse(
    DateOnly De,
    DateOnly Ate,
    decimal TotalConfirmado,
    int Quantidade,
    decimal TotalEstornado,
    int DizimistasQueContribuiram,
    decimal TicketMedioDizimo,
    IReadOnlyList<TotalPorChave<TipoContribuicao>> PorTipo,
    IReadOnlyList<TotalPorChave<FormaPagamento>> PorFormaPagamento,
    IReadOnlyList<TotalPorChave<string>> PorCongregacao);

public sealed record MesFinanceiroMembro(int Mes, decimal Dizimo, decimal Ofertas, decimal Total, bool DizimoEntregue);

public sealed record UltimaContribuicaoResponse(DateOnly Data, TipoContribuicao Tipo, decimal Valor);

/// <summary>Histórico financeiro do membro num ano: totais, mês a mês e regularidade do dízimo (por competência).</summary>
public sealed record FinanceiroMembroResponse(
    Guid MembroId,
    string Nome,
    bool Dizimista,
    decimal? ValorReferenciaDizimo,
    int Ano,
    decimal TotalAno,
    IReadOnlyList<TotalPorChave<TipoContribuicao>> PorTipo,
    IReadOnlyList<MesFinanceiroMembro> Meses,
    int MesesComDizimo,
    decimal TotalHistorico,
    DateOnly? PrimeiraContribuicao,
    UltimaContribuicaoResponse? UltimaContribuicao,
    IReadOnlyList<int> AnosComContribuicao);

/// <summary>Regularidade de um dizimista no ano: quais competências (meses) têm dízimo.</summary>
public sealed record RegularidadeDizimistaResponse(
    Guid MembroId,
    string Nome,
    string CongregacaoNome,
    decimal? ValorReferencia,
    IReadOnlyList<int> MesesEntregues,
    decimal TotalAno,
    DateOnly? UltimaCompetencia);

public sealed record ItemInforme(DateOnly Data, int Numero, TipoContribuicao Tipo, DateOnly? Competencia, FormaPagamento FormaPagamento, decimal Valor);

public sealed record ArquivoResponse(byte[] Conteudo, string NomeArquivo, string ContentType);
