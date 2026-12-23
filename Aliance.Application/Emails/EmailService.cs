using Aliance.Domain.Entities.Comunicacao;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Aliance.Application.Emails;

/// <summary>De onde veio o e-mail: igreja, categoria e a entidade de referência (para o log e para evitar repetição).</summary>
public sealed record EmailContexto(Guid? IgrejaId, CategoriaEmail Categoria, Guid? ReferenciaId = null);

public interface IEmailService
{
    /// <summary>Envia e registra no log. Grava imediatamente (commit próprio): chame depois de salvar o fluxo principal.</summary>
    Task<bool> EnviarAsync(EmailMensagem mensagem, EmailContexto contexto, CancellationToken ct);

    /// <summary>Envia em lote e registra cada envio. Devolve o resultado de cada um, na mesma ordem.</summary>
    Task<IReadOnlyList<EmailResultado>> EnviarLoteAsync(IReadOnlyList<(EmailMensagem Mensagem, EmailContexto Contexto)> envios, CancellationToken ct);
}

public class EmailService(IEmailSender sender, IRepository<EmailEnvio> log, IUnitOfWork uow, ILogger<EmailService> logger) : IEmailService
{
    public async Task<bool> EnviarAsync(EmailMensagem mensagem, EmailContexto contexto, CancellationToken ct)
    {
        var resultado = await sender.EnviarAsync(mensagem, ct);
        await RegistrarAsync([(mensagem, contexto, resultado)], ct);
        return resultado.Sucesso;
    }

    public async Task<IReadOnlyList<EmailResultado>> EnviarLoteAsync(IReadOnlyList<(EmailMensagem Mensagem, EmailContexto Contexto)> envios, CancellationToken ct)
    {
        if (envios.Count == 0)
            return [];

        var resultados = await sender.EnviarLoteAsync(envios.Select(e => e.Mensagem).ToList(), ct);
        await RegistrarAsync(envios.Select((e, i) => (e.Mensagem, e.Contexto, resultados[i])).ToList(), ct);
        return resultados;
    }

    private async Task RegistrarAsync(IReadOnlyList<(EmailMensagem Mensagem, EmailContexto Contexto, EmailResultado Resultado)> itens, CancellationToken ct)
    {
        try
        {
            log.AdicionarVarios(itens.Select(i => new EmailEnvio(i.Contexto.IgrejaId, i.Contexto.Categoria, i.Mensagem.Para,
                i.Mensagem.Assunto, i.Contexto.ReferenciaId, i.Resultado.Sucesso, i.Resultado.ProvedorId, i.Resultado.Erro)));
            await uow.CommitAsync(ct);
        }
        catch (Exception ex)
        {
            // O log de envio nunca deve derrubar o fluxo que disparou o e-mail.
            logger.LogError(ex, "Falha ao registrar o log de {Quantidade} e-mail(s).", itens.Count);
        }
    }
}
