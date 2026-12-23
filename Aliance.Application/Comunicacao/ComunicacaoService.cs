using Aliance.Application.Common;
using Aliance.Application.Emails;
using Aliance.Domain.Common;
using Aliance.Domain.Enums;

namespace Aliance.Application.Comunicacao;

public interface IComunicacaoService
{
    Task<Result<PreviaComunicadoResponse>> PreviaAsync(PreviaComunicadoRequest request, CancellationToken ct);
    Task<Result<ComunicadoResponse>> EnviarComunicadoAsync(EnviarComunicadoRequest request, CancellationToken ct);
    Task<Result<PagedResult<EmailEnvioResponse>>> ListarEmailsAsync(FiltroEmails filtro, CancellationToken ct);
}

public class ComunicacaoService(
    IComunicacaoQueries queries,
    IEmailService emailService,
    IMarcaService marcaService,
    ICurrentUser currentUser) : IComunicacaoService
{
    private const int LimiteDestinatarios = 3000;

    /// <summary>Um item por endereço de e-mail, com todos que o usam.</summary>
    private sealed record Selecao(int Destinatarios, int SemEmail, IReadOnlyList<IGrouping<string, Destinatario>> PorEmail)
    {
        public int EmailsRepetidos => Destinatarios - SemEmail - PorEmail.Count;
    }

    public async Task<Result<PreviaComunicadoResponse>> PreviaAsync(PreviaComunicadoRequest r, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var s = await SelecionarAsync(r, ct);
        return new PreviaComunicadoResponse(s.Destinatarios, s.PorEmail.Count, s.SemEmail, s.EmailsRepetidos);
    }

    public async Task<Result<ComunicadoResponse>> EnviarComunicadoAsync(EnviarComunicadoRequest r, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var assunto = Guard.Obrigatorio(r.Assunto, "Assunto", 150);
        var mensagem = Guard.Obrigatorio(r.Mensagem, "Mensagem", 10000);

        var selecao = await SelecionarAsync(new PreviaComunicadoRequest(r.Destino, r.DestinoId, r.IncluirCongregados, r.IncluirVisitantes), ct);
        var marca = await marcaService.ObterAsync(igrejaId, ct);

        var envios = selecao.PorEmail
            .Select(g => (EmailTemplates.Comunicado(marca, g.Key, g.Select(d => d.Nome).ToList(), assunto, mensagem),
                new EmailContexto(igrejaId, CategoriaEmail.Comunicado, g.First().MembroId)))
            .ToList();

        var enviados = (await emailService.EnviarLoteAsync(envios, ct)).Count(e => e.Sucesso);
        return new ComunicadoResponse(selecao.Destinatarios, enviados, envios.Count - enviados, selecao.SemEmail, selecao.EmailsRepetidos);
    }

    private async Task<Selecao> SelecionarAsync(PreviaComunicadoRequest r, CancellationToken ct)
    {
        Guard.EnumValido(r.Destino, "Destino");

        if (r.Destino != DestinoComunicado.TodaIgreja && r.DestinoId is null)
            throw new DomainException("Informe o destino do comunicado (congregação, ministério ou classe).");

        if (r.Destino == DestinoComunicado.Congregacao)
            currentUser.ValidarCongregacao(r.DestinoId);

        var situacoes = new List<SituacaoMembro> { SituacaoMembro.Membro };
        if (r.IncluirCongregados) situacoes.Add(SituacaoMembro.Congregado);
        if (r.IncluirVisitantes) situacoes.Add(SituacaoMembro.Visitante);

        var destinatarios = await queries.DestinatariosAsync(r.Destino, r.DestinoId, situacoes, currentUser.CongregacaoId, ct);

        if (destinatarios.Count > LimiteDestinatarios)
            throw new DomainException($"O comunicado ultrapassa o limite de {LimiteDestinatarios} destinatários. Divida por congregação.");

        return new Selecao(destinatarios.Count, destinatarios.Count(d => d.Email is null),
            destinatarios.Where(d => d.Email is not null).GroupBy(d => d.Email!).ToList());
    }

    public async Task<Result<PagedResult<EmailEnvioResponse>>> ListarEmailsAsync(FiltroEmails filtro, CancellationToken ct) =>
        await queries.EmailsAsync(currentUser.IgrejaAtual(), filtro, ct);
}
