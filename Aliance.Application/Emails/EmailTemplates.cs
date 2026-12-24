using System.Globalization;
using static Aliance.Application.Emails.EmailLayout;

namespace Aliance.Application.Emails;

public static class EmailTemplates
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    private static string Validade(int minutos) => minutos % 60 == 0
        ? (minutos == 60 ? "1 hora" : minutos % 1440 == 0 ? $"{minutos / 1440} dia(s)" : $"{minutos / 60} horas")
        : $"{minutos} minutos";

    private static string DataHora(DateTime data) => data.ToString("dddd, dd/MM/yyyy 'às' HH:mm", PtBr);

    public static string Moeda(decimal valor) => valor.ToString("C", PtBr);

    private static EmailMensagem Mensagem(EmailMarca marca, string para, string assunto, string preheader, string conteudo, string texto) =>
        new(para, assunto, Montar(marca, assunto, preheader, conteudo), texto,
            NomeRemetente: marca.NomeIgreja, ResponderPara: marca.EmailContato);

    public static EmailMensagem Convite(EmailMarca marca, string para, string nome, string perfil, string urlDefinirSenha, int validadeMinutos)
    {
        var primeiroNome = PrimeiroNome(nome);
        var assunto = $"Seu acesso ao sistema da {marca.NomeIgreja}";
        var validade = Validade(validadeMinutos);

        var conteudo = string.Concat(
            Paragrafo(Etiqueta($"Perfil: {perfil}", Brand, BrandWash), "margin:0 0 18px;"),
            Titulo("Você foi convidado(a)"),
            Paragrafo($"Olá, {H(primeiroNome)}! Você recebeu acesso ao sistema de gestão da <strong style=\"color:{Ink};\">{H(marca.NomeIgreja)}</strong>."),
            Paragrafo("Para começar, crie a sua senha:"),
            Botao("Criar minha senha", urlDefinirSenha),
            Caixa($"""<strong style="color:{Ink};">O link vale por {validade}.</strong> Depois disso, peça um novo convite ao administrador."""),
            Paragrafo($"Seu login é o e-mail <strong style=\"color:{Ink};\">{H(para)}</strong>.", $"font-size:14px;color:{Muted};"),
            LinkAlternativo(urlDefinirSenha));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}!",
            "",
            $"Você recebeu acesso ao sistema de gestão da {marca.NomeIgreja} (perfil: {perfil}).",
            "Crie a sua senha pelo link abaixo:",
            urlDefinirSenha,
            "",
            $"O link vale por {validade}. Seu login é o e-mail {para}.");

        return Mensagem(marca, para, assunto, $"Crie sua senha em até {validade}.", conteudo, texto);
    }

    /// <summary>Confirmação do cadastro público. Vai com a marca do Aliance: a igreja ainda não foi confirmada.</summary>
    public static EmailMensagem CadastroIgreja(string para, string nome, string nomeIgreja, string urlDefinirSenha, int validadeMinutos)
    {
        var marca = EmailMarca.Sistema;
        var primeiroNome = PrimeiroNome(nome);
        const string assunto = "Confirme o cadastro da sua igreja no Aliance";
        var validade = Validade(validadeMinutos);

        var conteudo = string.Concat(
            Titulo("Falta só criar a sua senha"),
            Paragrafo($"Olá, {H(primeiroNome)}! Recebemos o cadastro da igreja <strong style=\"color:{Ink};\">{H(nomeIgreja)}</strong> no Aliance."),
            Paragrafo("Para confirmar o seu e-mail e começar a usar, crie a sua senha:"),
            Botao("Criar minha senha", urlDefinirSenha),
            Caixa($"""
                <strong style="color:{Ink};">O link vale por {validade}.</strong> Se expirar, faça o cadastro de novo com o mesmo e-mail para receber outro.<br>
                Não foi você? Pode ignorar este e-mail.
                """),
            LinkAlternativo(urlDefinirSenha));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}!",
            "",
            $"Recebemos o cadastro da igreja {nomeIgreja} no Aliance.",
            "Para confirmar o seu e-mail e começar a usar, crie a sua senha:",
            urlDefinirSenha,
            "",
            $"O link vale por {validade}. Se expirar, faça o cadastro de novo com o mesmo e-mail para receber outro.",
            "Não foi você? Ignore este e-mail.");

        return Mensagem(marca, para, assunto, $"Crie sua senha em até {validade}.", conteudo, texto);
    }

    /// <summary>Tentaram cadastrar uma igreja com um e-mail que já tem conta.</summary>
    public static EmailMensagem ContaExistente(string para, string nome, string urlApp)
    {
        var marca = EmailMarca.Sistema;
        var primeiroNome = PrimeiroNome(nome);
        const string assunto = "Você já tem uma conta no Aliance";
        const string orientacao = "Se esqueceu a senha, use \"Esqueci minha senha\" na tela de entrada. Para cadastrar outra igreja, use um e-mail diferente.";

        var conteudo = string.Concat(
            Titulo("Você já tem uma conta"),
            Paragrafo($"Olá, {H(primeiroNome)}! Recebemos um cadastro de igreja com este e-mail, mas ele já tem uma conta no Aliance. Nenhuma igreja nova foi criada."),
            Botao("Entrar no Aliance", urlApp),
            Paragrafo(H(orientacao)),
            Paragrafo("Não foi você? Pode ignorar este e-mail: nada mudou na sua conta.", $"font-size:14px;color:{Muted};"));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}!",
            "",
            "Recebemos um cadastro de igreja com este e-mail, mas ele já tem uma conta no Aliance. Nenhuma igreja nova foi criada.",
            $"Entrar: {urlApp}",
            "",
            orientacao,
            "Não foi você? Ignore este e-mail: nada mudou na sua conta.");

        return Mensagem(marca, para, assunto, "Entre com a sua conta atual.", conteudo, texto);
    }

    public static EmailMensagem RecuperacaoSenha(EmailMarca marca, string para, string nome, string urlRedefinicao, int validadeMinutos)
    {
        var primeiroNome = PrimeiroNome(nome);
        const string assunto = "Redefina sua senha";
        var validade = Validade(validadeMinutos);

        var conteudo = string.Concat(
            Titulo("Redefina sua senha"),
            Paragrafo($"Olá, {H(primeiroNome)}. Recebemos um pedido para redefinir a senha da conta <strong style=\"color:{Ink};\">{H(para)}</strong>."),
            Botao("Criar nova senha", urlRedefinicao),
            Caixa($"""
                <strong style="color:{Ink};">O link vale por {validade}</strong> e só pode ser usado uma vez.<br>
                Não foi você? Pode ignorar este e-mail: sua senha atual continua valendo.
                """),
            LinkAlternativo(urlRedefinicao));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}.",
            "",
            $"Recebemos um pedido para redefinir a senha da conta {para}.",
            "Para criar uma nova senha, acesse:",
            urlRedefinicao,
            "",
            $"O link vale por {validade} e só pode ser usado uma vez.",
            "Não foi você? Ignore este e-mail: sua senha atual continua valendo.");

        return Mensagem(marca, para, assunto, $"Use o link em até {validade}.", conteudo, texto);
    }

    public sealed record DadosEscala(string Ministerio, string Funcoes, DateTime Inicio, string Evento, string? Local, string? Observacoes);

    public static EmailMensagem Escala(EmailMarca marca, string para, string nome, DadosEscala escala, string urlResposta)
    {
        var primeiroNome = PrimeiroNome(nome);
        var quando = DataHora(escala.Inicio);
        var assunto = $"Você foi escalado(a): {escala.Ministerio} · {escala.Inicio:dd/MM}";

        var conteudo = string.Concat(
            Paragrafo(Etiqueta(escala.Ministerio, Gold, GoldWash), "margin:0 0 18px;"),
            Titulo("Você está na escala"),
            Paragrafo($"Olá, {H(primeiroNome)}! Contamos com você neste serviço:"),
            DetalhesEscala(escala, quando),
            Paragrafo("Pode confirmar se estará presente? Se não puder, avise para o líder reorganizar a escala."),
            Botao("Confirmar ou recusar", urlResposta),
            LinkAlternativo(urlResposta));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}!",
            "",
            $"Você foi escalado(a) no ministério {escala.Ministerio} ({escala.Funcoes}).",
            $"Quando: {quando}",
            $"Evento: {escala.Evento}",
            escala.Local is null ? "" : $"Local: {escala.Local}",
            escala.Observacoes is null ? "" : $"Observações: {escala.Observacoes}",
            "",
            $"Confirme ou recuse: {urlResposta}");

        return Mensagem(marca, para, assunto, $"{escala.Funcoes} · {quando}. Confirme sua presença.", conteudo, texto);
    }

    public static EmailMensagem LembreteEscala(EmailMarca marca, string para, string nome, DadosEscala escala, bool confirmado, string urlResposta)
    {
        var primeiroNome = PrimeiroNome(nome);
        var quando = DataHora(escala.Inicio);
        var assunto = $"Lembrete: você serve amanhã ({escala.Ministerio})";

        var conteudo = string.Concat(
            Paragrafo(Etiqueta("Amanhã", Gold, GoldWash), "margin:0 0 18px;"),
            Titulo("Lembrete da sua escala"),
            Paragrafo($"Olá, {H(primeiroNome)}! Passando para lembrar do seu serviço:"),
            DetalhesEscala(escala, quando),
            confirmado
                ? Paragrafo("Obrigado por confirmar. Que Deus abençoe o seu serviço!")
                : string.Concat(Paragrafo("Você ainda não confirmou. Por favor, responda para o líder saber se pode contar com você:"), Botao("Confirmar ou recusar", urlResposta)));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}!",
            "",
            $"Lembrete: amanhã você serve no ministério {escala.Ministerio} ({escala.Funcoes}).",
            $"Quando: {quando}",
            $"Evento: {escala.Evento}",
            escala.Local is null ? "" : $"Local: {escala.Local}",
            confirmado ? "Obrigado por confirmar!" : $"Você ainda não confirmou: {urlResposta}");

        return Mensagem(marca, para, assunto, $"{escala.Funcoes} · {quando}", conteudo, texto);
    }

    /// <summary>A escala mudou de data ou de culto: pede nova confirmação.</summary>
    public static EmailMensagem EscalaAlterada(EmailMarca marca, string para, string nome, DadosEscala escala, DateTime inicioAnterior, string urlResposta)
    {
        var primeiroNome = PrimeiroNome(nome);
        var quando = DataHora(escala.Inicio);
        var assunto = $"Sua escala mudou: {escala.Ministerio} · {escala.Inicio:dd/MM}";
        var mudanca = escala.Inicio == inicioAnterior
            ? "A escala em que você serve foi alterada."
            : $"A escala em que você serve mudou de horário. Antes era {DataHora(inicioAnterior)}.";

        var conteudo = string.Concat(
            Paragrafo(Etiqueta(escala.Ministerio, Gold, GoldWash), "margin:0 0 18px;"),
            Titulo("Sua escala mudou"),
            Paragrafo($"Olá, {H(primeiroNome)}! {H(mudanca)} Agora ficou assim:"),
            DetalhesEscala(escala, quando),
            Paragrafo("Respostas anteriores não valem mais. Por favor, confirme de novo se estará presente:"),
            Botao("Confirmar ou recusar", urlResposta),
            LinkAlternativo(urlResposta));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}!",
            "",
            $"{mudanca} Agora ficou assim:",
            $"Ministério: {escala.Ministerio} ({escala.Funcoes})",
            $"Quando: {quando}",
            $"Evento: {escala.Evento}",
            escala.Local is null ? "" : $"Local: {escala.Local}",
            escala.Observacoes is null ? "" : $"Observações: {escala.Observacoes}",
            "",
            $"Respostas anteriores não valem mais. Confirme ou recuse: {urlResposta}");

        return Mensagem(marca, para, assunto, $"Agora: {quando}. Confirme de novo sua presença.", conteudo, texto);
    }

    /// <summary>A pessoa saiu da escala, ou a escala foi excluída.</summary>
    /// <param name="continuaComo">Funções que a pessoa mantém na mesma escala, se houver.</param>
    public static EmailMensagem EscalaRemovida(EmailMarca marca, string para, string nome, DadosEscala escala, string? continuaComo)
    {
        var primeiroNome = PrimeiroNome(nome);
        var quando = DataHora(escala.Inicio);
        var assunto = $"Você não está mais escalado(a): {escala.Ministerio} · {escala.Inicio:dd/MM}";
        var orientacao = continuaComo is null
            ? "Você não precisa mais comparecer para este serviço. Em caso de dúvida, fale com o líder do ministério."
            : $"Você continua nesta escala como: {continuaComo}.";

        var conteudo = string.Concat(
            Paragrafo(Etiqueta(escala.Ministerio, Gold, GoldWash), "margin:0 0 18px;"),
            Titulo("Mudança na escala"),
            Paragrafo($"Olá, {H(primeiroNome)}! Você não está mais escalado(a) para:"),
            DetalhesEscala(escala with { Observacoes = null }, quando),
            Paragrafo(H(orientacao)));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}!",
            "",
            $"Você não está mais escalado(a) no ministério {escala.Ministerio} ({escala.Funcoes}).",
            $"Quando seria: {quando}",
            $"Evento: {escala.Evento}",
            "",
            orientacao);

        return Mensagem(marca, para, assunto, $"{escala.Funcoes} · {quando}", conteudo, texto);
    }

    /// <summary>O culto da escala foi cancelado. O motivo não vai no e-mail: é um registro interno.</summary>
    public static EmailMensagem EscalaCultoCancelado(EmailMarca marca, string para, string nome, DadosEscala escala)
    {
        var primeiroNome = PrimeiroNome(nome);
        var quando = DataHora(escala.Inicio);
        var assunto = $"Culto cancelado: {escala.Evento} · {escala.Inicio:dd/MM}";
        const string orientacao = "Você não precisa comparecer para este serviço. Em caso de dúvida, fale com o líder do ministério.";

        var conteudo = string.Concat(
            Paragrafo(Etiqueta("Cancelado", Red, RedWash), "margin:0 0 18px;"),
            Titulo("O culto foi cancelado"),
            Paragrafo($"Olá, {H(primeiroNome)}! O culto em que você serviria no ministério {H(escala.Ministerio)} foi cancelado:"),
            DetalhesEscala(escala with { Observacoes = null }, quando),
            Paragrafo(orientacao));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}!",
            "",
            $"O culto em que você serviria no ministério {escala.Ministerio} ({escala.Funcoes}) foi cancelado.",
            $"Quando seria: {quando}",
            $"Evento: {escala.Evento}",
            "",
            orientacao);

        return Mensagem(marca, para, assunto, $"{quando}. Você não precisa comparecer.", conteudo, texto);
    }

    private static string DetalhesEscala(DadosEscala escala, string quando)
    {
        var linhas = new List<(string, string)>
        {
            ("Quando", quando),
            ("Evento", escala.Evento),
            ("Função", escala.Funcoes)
        };

        if (escala.Local is not null)
            linhas.Add(("Local", escala.Local));

        if (escala.Observacoes is not null)
            linhas.Add(("Observações", escala.Observacoes));

        return Detalhes([.. linhas]);
    }

    public static EmailMensagem Aniversario(EmailMarca marca, string para, string nome)
    {
        var primeiroNome = PrimeiroNome(nome);
        var assunto = $"Feliz aniversário, {primeiroNome}!";

        var conteudo = string.Concat(
            Titulo($"Feliz aniversário, {primeiroNome}!"),
            Paragrafo($"Hoje a família da <strong style=\"color:{Ink};\">{H(marca.NomeIgreja)}</strong> celebra a sua vida e agradece a Deus por você."),
            Caixa($"""<em style="color:{Ink};">"O Senhor te abençoe e te guarde; o Senhor faça resplandecer o seu rosto sobre ti e tenha misericórdia de ti."</em><br><span style="font-size:13px;color:{Muted};">Números 6.24-25</span>""", GoldWash),
            Paragrafo("Que este novo ano seja cheio da graça e da paz do Senhor. Um abraço de toda a igreja!"));

        var texto = Texto(marca,
            $"Feliz aniversário, {primeiroNome}!",
            "",
            $"Hoje a família da {marca.NomeIgreja} celebra a sua vida e agradece a Deus por você.",
            "\"O Senhor te abençoe e te guarde; o Senhor faça resplandecer o seu rosto sobre ti e tenha misericórdia de ti.\" (Números 6.24-25)",
            "",
            "Um abraço de toda a igreja!");

        return Mensagem(marca, para, assunto, "A igreja celebra a sua vida hoje.", conteudo, texto);
    }

    public sealed record DadosRecibo(int Numero, string Tipo, decimal Valor, DateOnly Data, string FormaPagamento, string? Competencia, string Congregacao);

    public static EmailMensagem ReciboContribuicao(EmailMarca marca, string para, string nome, DadosRecibo recibo)
    {
        var primeiroNome = PrimeiroNome(nome);
        var valor = Moeda(recibo.Valor);
        var assunto = $"Recibo nº {recibo.Numero} · {recibo.Tipo} de {valor}";

        var linhas = new List<(string, string)>
        {
            ("Recibo", $"nº {recibo.Numero}"),
            ("Tipo", recibo.Tipo),
            ("Valor", valor),
            ("Data", recibo.Data.ToString("dd/MM/yyyy", PtBr)),
            ("Forma de pagamento", recibo.FormaPagamento),
            ("Congregação", recibo.Congregacao)
        };

        if (recibo.Competencia is not null)
            linhas.Insert(2, ("Referente a", recibo.Competencia));

        var conteudo = string.Concat(
            Paragrafo(Etiqueta("Contribuição recebida", Green, GreenWash), "margin:0 0 18px;"),
            Titulo("Obrigado pela sua fidelidade"),
            Paragrafo($"Olá, {H(primeiroNome)}! Registramos a sua contribuição:"),
            Detalhes([.. linhas]),
            Paragrafo("\"Cada um contribua segundo propôs no seu coração, não com tristeza ou por necessidade; porque Deus ama ao que dá com alegria.\" (2 Coríntios 9.7)",
                $"font-size:14px;color:{Muted};font-style:italic;"));

        var texto = Texto(marca,
            $"Olá, {primeiroNome}!",
            "",
            $"Registramos a sua contribuição (recibo nº {recibo.Numero}):",
            $"Tipo: {recibo.Tipo}",
            recibo.Competencia is null ? "" : $"Referente a: {recibo.Competencia}",
            $"Valor: {valor}",
            $"Data: {recibo.Data:dd/MM/yyyy}",
            $"Forma de pagamento: {recibo.FormaPagamento}",
            "",
            "Obrigado pela sua fidelidade!");

        return Mensagem(marca, para, assunto, $"{recibo.Tipo} de {valor} em {recibo.Data:dd/MM/yyyy}.", conteudo, texto);
    }

    /// <param name="nomes">Todos os destinatários que usam este e-mail (famílias costumam dividir um só).</param>
    public static EmailMensagem Comunicado(EmailMarca marca, string para, IReadOnlyList<string> nomes, string assunto, string mensagem)
    {
        var primeiros = nomes.Select(PrimeiroNome).Distinct().ToList();
        var saudacao = primeiros.Count == 1 ? primeiros[0] : $"{string.Join(", ", primeiros[..^1])} e {primeiros[^1]}";

        var conteudo = string.Concat(
            Titulo(assunto),
            Paragrafo($"Olá, {H(saudacao)}!"),
            TextoLivre(mensagem));

        var preheader = mensagem.Replace("\n", " ");
        var texto = Texto(marca, $"Olá, {saudacao}!", "", mensagem);

        return Mensagem(marca, para, assunto, preheader.Length > 120 ? preheader[..120] + "…" : preheader, conteudo, texto);
    }
}
