using Aliance.Domain.Enums;
using System.Globalization;

namespace Aliance.Application.Financeiro;

/// <summary>Textos amigáveis dos enums financeiros (recibos, e-mails, PDFs).</summary>
public static class Rotulos
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public static string Tipo(TipoContribuicao tipo) => tipo switch
    {
        TipoContribuicao.Dizimo => "Dízimo",
        TipoContribuicao.Oferta => "Oferta",
        TipoContribuicao.Missoes => "Oferta de missões",
        TipoContribuicao.Campanha => "Campanha",
        TipoContribuicao.Voto => "Voto",
        _ => "Outra contribuição"
    };

    public static string Forma(FormaPagamento forma) => forma switch
    {
        FormaPagamento.Dinheiro => "Dinheiro",
        FormaPagamento.Pix => "PIX",
        FormaPagamento.CartaoDebito => "Cartão de débito",
        FormaPagamento.CartaoCredito => "Cartão de crédito",
        FormaPagamento.Transferencia => "Transferência",
        FormaPagamento.Cheque => "Cheque",
        FormaPagamento.Boleto => "Boleto",
        _ => forma.ToString()
    };

    public static string? Competencia(DateOnly? competencia) =>
        competencia?.ToString("MMMM 'de' yyyy", PtBr) is { } texto ? char.ToUpper(texto[0]) + texto[1..] : null;
}
