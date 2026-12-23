using Aliance.Domain.Common;
using Aliance.Application.Common;
using Aliance.Application.Configurations;
using Aliance.Application.Emails;
using Aliance.Domain.Entities.Ministerios;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Aliance.Application.Rotinas;

public sealed record AniversarianteRotina(Guid IgrejaId, Guid MembroId, string Nome, string Email);

public sealed record LembreteRotina(
    Guid IgrejaId, Guid EscalaId, Guid MembroId, string Nome, string Email, string Ministerio, IReadOnlyList<string> Funcoes,
    DateTime Inicio, string Evento, string? Local, string? Observacoes, bool Confirmado, string Token, IReadOnlyList<Guid> ItemIds);

/// <summary>Consultas das rotinas automáticas. Rodam fora de requisição: enxergam todas as igrejas.</summary>
public interface IRotinaQueries
{
    /// <summary>Aniversariantes do dia com e-mail que ainda não receberam o parabéns neste ano.</summary>
    Task<List<AniversarianteRotina>> AniversariantesSemParabensAsync(DateOnly hoje, CancellationToken ct);

    /// <summary>Escalados (publicados, não recusados) para a data, sem lembrete enviado.</summary>
    Task<List<LembreteRotina>> LembretesPendentesAsync(DateOnly data, CancellationToken ct);
}

public interface IRotinasService
{
    Task<int> EnviarAniversariosAsync(CancellationToken ct);
    Task<int> EnviarLembretesEscalaAsync(CancellationToken ct);
}

public class RotinasService(
    IRotinaQueries queries,
    IRepository<EscalaItem> itens,
    IEmailService emailService,
    IMarcaService marcaService,
    IOptions<EmailOptions> emailOptions,
    IUnitOfWork uow,
    ILogger<RotinasService> logger) : IRotinasService
{
    public async Task<int> EnviarAniversariosAsync(CancellationToken ct)
    {
        var lista = await queries.AniversariantesSemParabensAsync(FusoBrasilia.Hoje, ct);
        if (lista.Count == 0)
            return 0;

        var envios = new List<(EmailMensagem, EmailContexto)>();
        foreach (var a in lista)
        {
            var marca = await marcaService.ObterAsync(a.IgrejaId, ct);
            envios.Add((EmailTemplates.Aniversario(marca, a.Email, a.Nome), new EmailContexto(a.IgrejaId, CategoriaEmail.Aniversario, a.MembroId)));
        }

        var enviados = (await emailService.EnviarLoteAsync(envios, ct)).Count(r => r.Sucesso);
        logger.LogInformation("Rotina de aniversários: {Enviados}/{Total} e-mail(s) enviados.", enviados, lista.Count);
        return enviados;
    }

    public async Task<int> EnviarLembretesEscalaAsync(CancellationToken ct)
    {
        var amanha = FusoBrasilia.Hoje.AddDays(1);
        var lista = await queries.LembretesPendentesAsync(amanha, ct);
        if (lista.Count == 0)
            return 0;

        var baseUrl = emailOptions.Value.ApiPublicUrl.TrimEnd('/');
        var envios = new List<(EmailMensagem, EmailContexto)>();

        foreach (var l in lista)
        {
            var marca = await marcaService.ObterAsync(l.IgrejaId, ct);
            var dados = new EmailTemplates.DadosEscala(l.Ministerio, string.Join(", ", l.Funcoes), l.Inicio, l.Evento, l.Local, l.Observacoes);
            envios.Add((EmailTemplates.LembreteEscala(marca, l.Email, l.Nome, dados, l.Confirmado, $"{baseUrl}/escala/{l.Token}"),
                new EmailContexto(l.IgrejaId, CategoriaEmail.LembreteEscala, l.ItemIds[0])));
        }

        // Marca antes de enviar: se o envio falhar, fica no log, mas não repete a cada execução.
        var ids = lista.SelectMany(l => l.ItemIds).ToList();
        foreach (var item in await itens.ListarAsync(i => ids.Contains(i.Id), ct))
            item.MarcarLembreteEnviado();
        await uow.CommitAsync(ct);

        var enviados = (await emailService.EnviarLoteAsync(envios, ct)).Count(r => r.Sucesso);
        logger.LogInformation("Rotina de lembretes de escala: {Enviados}/{Total} e-mail(s) enviados.", enviados, lista.Count);
        return enviados;
    }
}
