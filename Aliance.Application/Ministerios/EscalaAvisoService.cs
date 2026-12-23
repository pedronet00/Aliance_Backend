using Aliance.Application.Common;
using Aliance.Application.Configurations;
using Aliance.Application.Emails;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Entities.Ministerios;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace Aliance.Application.Ministerios;

/// <summary>E-mails da escala para a equipe. Chame sempre depois de gravar a alteração que originou o aviso.</summary>
public interface IEscalaAvisoService
{
    /// <summary>"Você foi escalado(a)", com o link para confirmar ou recusar.</summary>
    Task<AvisoEscalaResponse> ConvocarAsync(Escala escala, IReadOnlyList<EscalaItem> itens, CancellationToken ct);

    /// <summary>A escala mudou de data ou de culto: avisa toda a equipe e pede nova confirmação.</summary>
    Task<AvisoEscalaResponse> AvisarMudancaAsync(Escala escala, DateTime inicioAnterior, CancellationToken ct);

    /// <summary>A escala foi excluída ou alguém foi tirado dela. Quem já tinha recusado não é avisado.</summary>
    Task<AvisoEscalaResponse> AvisarSaidaAsync(Escala escala, IReadOnlyList<EscalaItem> removidos, CancellationToken ct);

    /// <summary>O culto foi cancelado. Quem já tinha recusado não é avisado.</summary>
    Task<AvisoEscalaResponse> AvisarCancelamentoAsync(Escala escala, CancellationToken ct);
}

public class EscalaAvisoService(
    IRepository<Ministerio> ministerios,
    IRepository<Membro> membros,
    IRepository<Culto> cultos,
    IEmailService emailService,
    IMarcaService marcaService,
    IOptions<EmailOptions> emailOptions,
    IUnitOfWork uow) : IEscalaAvisoService
{
    /// <param name="FuncoesRestantes">Funções que a pessoa mantém na escala, fora as do aviso (só interessa na saída).</param>
    private sealed record Dados(EmailMarca Marca, string Email, string Nome, EmailTemplates.DadosEscala Escala, string? FuncoesRestantes, string Url);

    public async Task<AvisoEscalaResponse> ConvocarAsync(Escala escala, IReadOnlyList<EscalaItem> itens, CancellationToken ct)
    {
        // O e-mail cita todas as funções da pessoa na escala, e o link responde por todas elas.
        var pessoas = itens.Select(i => i.MembroId).ToHashSet();
        var todos = escala.Itens.Where(i => pessoas.Contains(i.MembroId)).ToList();

        return await EnviarAsync(escala, todos, d => EmailTemplates.Escala(d.Marca, d.Email, d.Nome, d.Escala, d.Url), marcarNotificado: true, ct);
    }

    public Task<AvisoEscalaResponse> AvisarMudancaAsync(Escala escala, DateTime inicioAnterior, CancellationToken ct) =>
        EnviarAsync(escala, escala.Itens.ToList(), d => EmailTemplates.EscalaAlterada(d.Marca, d.Email, d.Nome, d.Escala, inicioAnterior, d.Url), marcarNotificado: true, ct);

    public Task<AvisoEscalaResponse> AvisarSaidaAsync(Escala escala, IReadOnlyList<EscalaItem> removidos, CancellationToken ct) =>
        EnviarAsync(escala, removidos.Where(i => i.Confirmacao != StatusConfirmacao.Recusado).ToList(),
            d => EmailTemplates.EscalaRemovida(d.Marca, d.Email, d.Nome, d.Escala, d.FuncoesRestantes), marcarNotificado: false, ct);

    public Task<AvisoEscalaResponse> AvisarCancelamentoAsync(Escala escala, CancellationToken ct) =>
        EnviarAsync(escala, escala.Itens.Where(i => i.Confirmacao != StatusConfirmacao.Recusado).ToList(),
            d => EmailTemplates.EscalaCultoCancelado(d.Marca, d.Email, d.Nome, d.Escala), marcarNotificado: false, ct);

    /// <summary>Um e-mail por pessoa. Só quem teve o envio aceito fica como notificado; o resto pode ser reenviado.</summary>
    private async Task<AvisoEscalaResponse> EnviarAsync(Escala escala, IReadOnlyList<EscalaItem> itens, Func<Dados, EmailMensagem> montar,
        bool marcarNotificado, CancellationToken ct)
    {
        if (itens.Count == 0)
            return AvisoEscalaResponse.Vazio;

        var ministerio = await ministerios.ObterOuFalharAsync(escala.MinisterioId, "Ministério", ct);
        var culto = escala.CultoId is { } cultoId ? await cultos.ObterPorIdAsync(cultoId, ct) : null;
        var evento = EscalaService.DescricaoEvento(escala, culto);
        var marca = await marcaService.ObterAsync(escala.IgrejaId, ct);
        var baseUrl = emailOptions.Value.ApiPublicUrl.TrimEnd('/');

        var ids = itens.Select(i => i.MembroId).Distinct().ToList();
        var pessoas = (await membros.ListarAsync(m => ids.Contains(m.Id), ct)).ToDictionary(m => m.Id);

        var destinos = new List<(string Nome, List<EscalaItem> Itens)>();
        var envios = new List<(EmailMensagem, EmailContexto)>();
        var semEmail = new List<string>();

        foreach (var grupo in itens.GroupBy(i => i.MembroId))
        {
            var membro = pessoas[grupo.Key];
            if (membro.Email is null)
            {
                semEmail.Add(membro.Nome);
                continue;
            }

            var doGrupo = grupo.ToList();
            var restantes = escala.Itens.Where(i => i.MembroId == membro.Id && doGrupo.All(g => g.Id != i.Id)).ToList();
            var detalhes = new EmailTemplates.DadosEscala(ministerio.Nome, NomesFuncoes(ministerio, doGrupo), escala.Inicio, evento, culto?.Local.Nome, escala.Observacoes);

            envios.Add((montar(new Dados(marca, membro.Email.Endereco, membro.Nome, detalhes,
                    restantes.Count == 0 ? null : NomesFuncoes(ministerio, restantes), $"{baseUrl}/escala/{doGrupo[0].Token}")),
                new EmailContexto(escala.IgrejaId, CategoriaEmail.Escala, doGrupo[0].Id)));
            destinos.Add((membro.Nome, doGrupo));
        }

        var resultados = await emailService.EnviarLoteAsync(envios, ct);
        var falhas = destinos.Where((_, i) => !resultados[i].Sucesso).Select(d => d.Nome).ToList();

        if (marcarNotificado)
        {
            foreach (var item in destinos.Where((_, i) => resultados[i].Sucesso).SelectMany(d => d.Itens))
                item.MarcarNotificado();

            // O e-mail já saiu: grava mesmo que o cliente tenha desistido da requisição.
            await uow.CommitAsync(CancellationToken.None);
        }

        return new AvisoEscalaResponse(destinos.Count - falhas.Count, semEmail, falhas.Count, falhas);
    }

    private static string NomesFuncoes(Ministerio ministerio, IEnumerable<EscalaItem> itens) =>
        string.Join(", ", itens.Select(i => ministerio.Funcoes.First(f => f.Id == i.FuncaoMinisterioId).Nome));
}
