namespace Aliance.Application.Documentos;

/// <summary>Valor monetário por extenso em português (para recibos). Ex.: 1.250,30 → "mil duzentos e cinquenta reais e trinta centavos".</summary>
public static class Extenso
{
    private static readonly string[] Unidades = ["", "um", "dois", "três", "quatro", "cinco", "seis", "sete", "oito", "nove", "dez",
        "onze", "doze", "treze", "quatorze", "quinze", "dezesseis", "dezessete", "dezoito", "dezenove"];
    private static readonly string[] Dezenas = ["", "", "vinte", "trinta", "quarenta", "cinquenta", "sessenta", "setenta", "oitenta", "noventa"];
    private static readonly string[] Centenas = ["", "cento", "duzentos", "trezentos", "quatrocentos", "quinhentos", "seiscentos", "setecentos", "oitocentos", "novecentos"];

    public static string Reais(decimal valor)
    {
        valor = Math.Round(Math.Abs(valor), 2);
        var inteiro = (long)Math.Floor(valor);
        var centavos = (int)((valor - inteiro) * 100);

        var partes = new List<string>();
        if (inteiro > 0)
            partes.Add($"{Numero(inteiro)}{(inteiro % 1_000_000 == 0 ? " de" : "")} {(inteiro == 1 ? "real" : "reais")}");
        if (centavos > 0)
            partes.Add($"{Numero(centavos)} {(centavos == 1 ? "centavo" : "centavos")}");

        return partes.Count == 0 ? "zero real" : string.Join(" e ", partes);
    }

    private static string Numero(long n)
    {
        if (n == 0) return "zero";

        var grupos = new List<string>();
        var escalas = new[] { ("", ""), ("mil", "mil"), ("milhão", "milhões"), ("bilhão", "bilhões") };
        var indice = 0;
        var resto = n;
        var trios = new List<(int Valor, int Escala)>();

        while (resto > 0)
        {
            trios.Add(((int)(resto % 1000), indice));
            resto /= 1000;
            indice++;
        }

        for (var i = trios.Count - 1; i >= 0; i--)
        {
            var (valor, escala) = trios[i];
            if (valor == 0) continue;

            var texto = escala == 1 && valor == 1 ? "mil" : Trio(valor) + (escala == 0 ? "" : " " + (valor == 1 ? escalas[escala].Item1 : escalas[escala].Item2));
            grupos.Add(texto);
        }

        // "e" antes do último grupo quando ele é < 100 ou centena redonda (ex.: "mil e duzentos", "mil e cinquenta").
        if (grupos.Count > 1)
        {
            var ultimo = trios[0].Valor;
            if (ultimo > 0 && (ultimo < 100 || ultimo % 100 == 0))
                return string.Join(" ", grupos.Take(grupos.Count - 1)) + " e " + grupos[^1];
        }

        return string.Join(" ", grupos);
    }

    private static string Trio(int n)
    {
        if (n == 100) return "cem";

        var c = n / 100;
        var r = n % 100;
        var partes = new List<string>();

        if (c > 0) partes.Add(Centenas[c]);
        if (r > 0) partes.Add(r < 20 ? Unidades[r] : Dezenas[r / 10] + (r % 10 > 0 ? " e " + Unidades[r % 10] : ""));

        return string.Join(" e ", partes);
    }
}
