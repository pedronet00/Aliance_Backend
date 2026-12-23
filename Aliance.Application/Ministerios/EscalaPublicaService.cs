using Aliance.Domain.Common;
using Aliance.Application.Common;
using Aliance.Application.Emails;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Entities.Ministerios;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;

namespace Aliance.Application.Ministerios;

/// <summary>Confirmação de escala pelo link do e-mail (sem login): o token identifica a pessoa e a escala.</summary>
public interface IEscalaPublicaService
{
    Task<EscalaPublicaResponse?> ObterAsync(string token, CancellationToken ct);
    Task<EscalaPublicaResponse?> ResponderAsync(string token, bool confirmar, string? motivo, CancellationToken ct);
}

public class EscalaPublicaService(
    IRepository<EscalaItem> itens,
    IRepository<Escala> escalas,
    IRepository<Ministerio> ministerios,
    IRepository<Membro> membros,
    IRepository<Culto> cultos,
    IMarcaService marcaService,
    IUnitOfWork uow) : IEscalaPublicaService
{
    public async Task<EscalaPublicaResponse?> ObterAsync(string token, CancellationToken ct)
    {
        var contexto = await CarregarAsync(token, ct);
        return contexto is null ? null : await MontarAsync(contexto.Value, ct);
    }

    public async Task<EscalaPublicaResponse?> ResponderAsync(string token, bool confirmar, string? motivo, CancellationToken ct)
    {
        var contexto = await CarregarAsync(token, ct);
        if (contexto is null)
            return null;

        var (item, escala, _) = contexto.Value;
        EscalaResposta.Aplicar(escala, item.MembroId, confirmar, motivo);
        await uow.CommitAsync(ct);
        return await MontarAsync(contexto.Value, ct);
    }

    private async Task<(EscalaItem Item, Escala Escala, Ministerio Ministerio)?> CarregarAsync(string token, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length > 64)
            return null;

        var item = (await itens.ListarAsync(i => i.Token == token, ct)).FirstOrDefault();
        if (item is null)
            return null;

        var escala = await escalas.ObterPorIdAsync(item.EscalaId, ct);
        var ministerio = escala is null ? null : await ministerios.ObterPorIdAsync(escala.MinisterioId, ct);
        return escala is null || ministerio is null ? null : (item, escala, ministerio);
    }

    private async Task<EscalaPublicaResponse> MontarAsync((EscalaItem Item, Escala Escala, Ministerio Ministerio) c, CancellationToken ct)
    {
        var membro = await membros.ObterOuFalharAsync(c.Item.MembroId, "Membro", ct);
        var culto = c.Escala.CultoId is { } cultoId ? await cultos.ObterPorIdAsync(cultoId, ct) : null;
        var marca = await marcaService.ObterAsync(c.Escala.IgrejaId, ct);

        var doMembro = c.Escala.Itens.Where(i => i.MembroId == membro.Id).ToList();
        var funcoes = doMembro.Select(i => c.Ministerio.Funcoes.First(f => f.Id == i.FuncaoMinisterioId).Nome).ToList();

        return new EscalaPublicaResponse(marca.NomeIgreja, membro.Nome, c.Ministerio.Nome, funcoes, c.Escala.Inicio,
            EscalaService.DescricaoEvento(c.Escala, culto), culto?.Local.Nome, doMembro.First().Confirmacao,
            CultoCancelado: culto?.Status == StatusCulto.Cancelado,
            PodeResponder: c.Escala.Publicada && c.Escala.Inicio > FusoBrasilia.Agora && culto?.Status != StatusCulto.Cancelado);
    }
}
