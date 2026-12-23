using Aliance.Application.Documentos;
using Aliance.Application.Financeiro;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace Aliance.Infrastructure.Documentos;

public class QuestPdfGenerator : IPdfGenerator
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");
    private const string Tinta = "#231B2E";
    private const string Suave = "#6E6578";
    private const string Linha = "#E4DFE8";
    private const string Marca = "#2A1F3D";

    static QuestPdfGenerator() => QuestPDF.Settings.License = LicenseType.Community;

    private static string Moeda(decimal v) => v.ToString("C", PtBr);

    public byte[] Recibo(ReciboPdf d) => Document.Create(doc =>
    {
        doc.Page(page =>
        {
            page.Size(PageSizes.A5.Landscape());
            page.Margin(28);
            page.DefaultTextStyle(t => t.FontSize(10).FontColor(Tinta));

            page.Header().Element(c => Cabecalho(c, d.Igreja));

            page.Content().PaddingVertical(14).Column(col =>
            {
                col.Spacing(10);
                col.Item().Row(row =>
                {
                    row.RelativeItem().Text($"RECIBO DE CONTRIBUIÇÃO Nº {d.Numero}").FontSize(14).Bold().FontColor(Marca);
                    row.ConstantItem(150).AlignRight().Background("#F1EBFA").Padding(6).AlignCenter().Text(Moeda(d.Valor)).FontSize(14).Bold();
                });

                col.Item().Text(t =>
                {
                    t.Span("Recebemos de ");
                    t.Span(d.Contribuinte).Bold();
                    if (d.CpfContribuinte is not null) t.Span($" (CPF {d.CpfContribuinte})");
                    t.Span(" a importância de ");
                    t.Span($"{Moeda(d.Valor)} ({d.ValorPorExtenso})").Bold();
                    t.Span($", referente a {d.Tipo.ToLower(PtBr)}");
                    if (d.Competencia is not null) t.Span($" de {d.Competencia.ToLower(PtBr)}");
                    t.Span(".");
                });

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c => { c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                    Campo(table, "Data", d.Data.ToString("dd/MM/yyyy", PtBr));
                    Campo(table, "Forma de pagamento", d.FormaPagamento);
                    Campo(table, "Congregação", d.Congregacao);
                });

                if (d.Descricao is not null)
                    col.Item().Text($"Observação: {d.Descricao}").FontColor(Suave);

                if (d.Estornada)
                    col.Item().Background("#FBE5E3").Padding(6).Text("ESTA CONTRIBUIÇÃO FOI ESTORNADA E NÃO TEM VALIDADE COMO RECIBO.").Bold().FontColor("#A3302A");

                col.Item().PaddingTop(18).Row(row =>
                {
                    row.RelativeItem();
                    row.ConstantItem(220).Column(a =>
                    {
                        a.Item().BorderBottom(0.8f).BorderColor(Tinta).Height(20);
                        a.Item().AlignCenter().Text("Tesouraria").FontColor(Suave);
                    });
                });
            });

            page.Footer().Element(c => Rodape(c, d.EmitidoEm));
        });
    }).GeneratePdf();

    public byte[] InformeAnual(InformeAnualPdf d) => Document.Create(doc =>
    {
        doc.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(36);
            page.DefaultTextStyle(t => t.FontSize(10).FontColor(Tinta));

            page.Header().Element(c => Cabecalho(c, d.Igreja));

            page.Content().PaddingVertical(16).Column(col =>
            {
                col.Spacing(10);
                col.Item().Text($"Informe anual de contribuições · {d.Ano}").FontSize(15).Bold().FontColor(Marca);
                col.Item().Text(t =>
                {
                    t.Span("Declaramos, para os devidos fins, que ");
                    t.Span(d.Membro).Bold();
                    if (d.Cpf is not null) t.Span($", CPF {d.Cpf},");
                    t.Span($" realizou as contribuições abaixo a esta igreja no ano de {d.Ano}, totalizando ");
                    t.Span(Moeda(d.Total)).Bold();
                    t.Span(".");
                });

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.ConstantColumn(70);
                        c.ConstantColumn(55);
                        c.RelativeColumn(2);
                        c.RelativeColumn(2);
                        c.RelativeColumn(2);
                        c.ConstantColumn(80);
                    });

                    table.Header(h =>
                    {
                        foreach (var titulo in new[] { "Data", "Recibo", "Tipo", "Referência", "Forma", "Valor" })
                            h.Cell().Background("#F1EBFA").Padding(5).Text(titulo).Bold().FontSize(9);
                    });

                    foreach (var i in d.Itens)
                    {
                        Celula(table, i.Data.ToString("dd/MM/yyyy", PtBr));
                        Celula(table, i.Numero.ToString());
                        Celula(table, Rotulos.Tipo(i.Tipo));
                        Celula(table, Rotulos.Competencia(i.Competencia) ?? "-");
                        Celula(table, Rotulos.Forma(i.FormaPagamento));
                        table.Cell().BorderBottom(0.5f).BorderColor(Linha).Padding(5).AlignRight().Text(Moeda(i.Valor));
                    }
                });

                col.Item().AlignRight().Width(260).Table(table =>
                {
                    table.ColumnsDefinition(c => { c.RelativeColumn(); c.ConstantColumn(100); });
                    foreach (var g in d.Itens.GroupBy(i => i.Tipo).OrderByDescending(g => g.Sum(i => i.Valor)))
                    {
                        table.Cell().Padding(3).Text(Rotulos.Tipo(g.Key)).FontColor(Suave);
                        table.Cell().Padding(3).AlignRight().Text(Moeda(g.Sum(i => i.Valor)));
                    }
                    table.Cell().BorderTop(0.8f).Padding(3).Text("Total").Bold();
                    table.Cell().BorderTop(0.8f).Padding(3).AlignRight().Text(Moeda(d.Total)).Bold();
                });

                col.Item().PaddingTop(30).AlignCenter().Width(260).Column(a =>
                {
                    a.Item().BorderBottom(0.8f).BorderColor(Tinta).Height(24);
                    a.Item().AlignCenter().Text("Tesouraria").FontColor(Suave);
                });
            });

            page.Footer().Element(c => Rodape(c, d.EmitidoEm));
        });
    }).GeneratePdf();

    private static void Cabecalho(IContainer c, CabecalhoIgreja igreja) =>
        c.BorderBottom(1).BorderColor(Marca).PaddingBottom(8).Column(col =>
        {
            col.Item().Text(igreja.Nome).FontSize(14).Bold().FontColor(Marca);
            if (igreja.Cnpj is not null) col.Item().Text($"CNPJ {igreja.Cnpj}").FontSize(9).FontColor(Suave);
            if (igreja.Endereco is not null) col.Item().Text(igreja.Endereco).FontSize(9).FontColor(Suave);
            if (igreja.Contato is not null) col.Item().Text(igreja.Contato).FontSize(9).FontColor(Suave);
        });

    private static void Rodape(IContainer c, DateTime emitidoEm) =>
        c.AlignCenter().Text($"Emitido em {emitidoEm:dd/MM/yyyy HH:mm} pelo Aliance").FontSize(8).FontColor(Suave);

    private static void Campo(TableDescriptor table, string rotulo, string valor) =>
        table.Cell().Column(c =>
        {
            c.Item().Text(rotulo).FontSize(8).FontColor(Suave);
            c.Item().Text(valor).Bold();
        });

    private static void Celula(TableDescriptor table, string texto) =>
        table.Cell().BorderBottom(0.5f).BorderColor(Linha).Padding(5).Text(texto);
}
