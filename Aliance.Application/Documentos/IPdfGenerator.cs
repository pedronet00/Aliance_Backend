using Aliance.Application.Financeiro;

namespace Aliance.Application.Documentos;

public sealed record CabecalhoIgreja(string Nome, string? Cnpj, string? Endereco, string? Contato);

public sealed record ReciboPdf(
    CabecalhoIgreja Igreja,
    int Numero,
    string Contribuinte,
    string? CpfContribuinte,
    string Tipo,
    decimal Valor,
    string ValorPorExtenso,
    DateOnly Data,
    string? Competencia,
    string FormaPagamento,
    string Congregacao,
    string? Descricao,
    bool Estornada,
    DateTime EmitidoEm);

public sealed record InformeAnualPdf(
    CabecalhoIgreja Igreja,
    int Ano,
    string Membro,
    string? Cpf,
    IReadOnlyList<ItemInforme> Itens,
    decimal Total,
    DateTime EmitidoEm);

/// <summary>Geração de documentos em PDF (QuestPDF na infraestrutura).</summary>
public interface IPdfGenerator
{
    byte[] Recibo(ReciboPdf dados);
    byte[] InformeAnual(InformeAnualPdf dados);
}
