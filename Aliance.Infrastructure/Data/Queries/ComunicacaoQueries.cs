using Aliance.Application.Common;
using Aliance.Application.Comunicacao;
using Aliance.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Aliance.Infrastructure.Data.Queries;

public class ComunicacaoQueries(AppDbContext ctx) : IComunicacaoQueries
{
    public async Task<List<Destinatario>> DestinatariosAsync(DestinoComunicado destino, Guid? destinoId, IReadOnlyCollection<SituacaoMembro> situacoes,
        Guid? congregacaoEscopo, CancellationToken ct)
    {
        var q = ctx.Membros.AsNoTracking().Where(m => m.Status == StatusMembro.Ativo && situacoes.Contains(m.Situacao));

        if (congregacaoEscopo is not null)
            q = q.Where(m => m.CongregacaoId == congregacaoEscopo);

        q = destino switch
        {
            DestinoComunicado.Congregacao => q.Where(m => m.CongregacaoId == destinoId),
            DestinoComunicado.Ministerio => q.Where(m => ctx.MinisteriosIntegrantes.Any(i => i.MinisterioId == destinoId && i.Ativo && i.MembroId == m.Id)),
            DestinoComunicado.ClasseEbd => q.Where(m => ctx.MatriculasEbd.Any(x => x.ClasseEbdId == destinoId && x.Ativa && x.MembroId == m.Id)
                || ctx.ClassesEbd.Any(c => c.Id == destinoId && c.Professores.Any(p => p.Id == m.Id))),
            _ => q
        };

        var lista = await q.Select(m => new { m.Id, m.Nome, m.Email }).ToListAsync(ct);
        return lista.Select(m => new Destinatario(m.Id, m.Nome, m.Email?.Endereco)).ToList();
    }

    public async Task<PagedResult<EmailEnvioResponse>> EmailsAsync(Guid igrejaId, FiltroEmails f, CancellationToken ct)
    {
        var q = ctx.EmailsEnviados.AsNoTracking().Where(e => e.IgrejaId == igrejaId);

        if (f.Categoria is not null) q = q.Where(e => e.Categoria == f.Categoria);
        if (f.Sucesso is not null) q = q.Where(e => e.Sucesso == f.Sucesso);
        if (f.De is not null) { var de = QueryHelpers.InicioDoDia(f.De.Value).AddHours(3); q = q.Where(e => e.EnviadoEm >= de); }
        if (f.Ate is not null) { var ate = QueryHelpers.FimDoDia(f.Ate.Value).AddHours(3); q = q.Where(e => e.EnviadoEm <= ate); }
        if (!string.IsNullOrWhiteSpace(f.Busca)) q = q.Where(e => e.Para.Contains(f.Busca.Trim()) || e.Assunto.Contains(f.Busca.Trim()));

        var total = await q.CountAsync(ct);
        var itens = await q.OrderByDescending(e => e.EnviadoEm).Skip(f.Pular).Take(f.TamanhoPagina)
            .Select(e => new EmailEnvioResponse(e.Id, e.Categoria, e.Para, e.Assunto, e.Sucesso, e.Erro, e.EnviadoEm))
            .ToListAsync(ct);

        return new PagedResult<EmailEnvioResponse>(itens, f.Pagina, f.TamanhoPagina, total);
    }
}
