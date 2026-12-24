using Aliance.Application.Common;
using Aliance.Application.Igrejas;
using Aliance.Application.Usuarios;
using Aliance.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Aliance.Infrastructure.Data.Queries;

public class IgrejaQueries(AppDbContext ctx) : IIgrejaQueries
{
    public async Task<List<IgrejaResponse>> ListarAsync(string? busca, CancellationToken ct)
    {
        var q = ctx.Igrejas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
            q = q.Where(i => i.Nome.Contains(busca.Trim()) || (i.NomeCurto != null && i.NomeCurto.Contains(busca.Trim())));

        return await Projetar(q.OrderBy(i => i.Nome)).ToListAsync(ct);
    }

    public Task<IgrejaResponse?> ObterAsync(Guid id, CancellationToken ct) =>
        Projetar(ctx.Igrejas.AsNoTracking().Where(i => i.Id == id)).FirstOrDefaultAsync(ct);

    private IQueryable<IgrejaResponse> Projetar(IQueryable<Domain.Entities.Igrejas.Igreja> q) =>
        q.Select(i => new IgrejaResponse(
            i.Id, i.Nome, i.NomeCurto,
            i.Cnpj == null ? null : i.Cnpj.Valor,
            i.Email == null ? null : i.Email.Endereco,
            i.Telefone == null ? null : i.Telefone.Numero,
            EnderecoDto.De(i.Endereco), i.LogoUrl, i.Ativa, i.DataCriacao,
            ctx.Congregacoes.IgnoreQueryFilters().Count(c => c.IgrejaId == i.Id),
            ctx.Users.Any(u => u.IgrejaId == i.Id && u.PasswordHash != null)));

    public async Task<List<CongregacaoResponse>> ListarCongregacoesAsync(bool incluirInativas, Guid? somente, CancellationToken ct)
    {
        var q = ctx.Congregacoes.AsNoTracking();
        if (!incluirInativas) q = q.Where(c => c.Ativa);
        if (somente is not null) q = q.Where(c => c.Id == somente);

        return await q
            .OrderByDescending(c => c.EhSede).ThenBy(c => c.Nome)
            .Select(c => new CongregacaoResponse(
                c.Id, c.Nome, c.EhSede, EnderecoDto.De(c.Endereco),
                c.Telefone == null ? null : c.Telefone.Numero,
                c.Email == null ? null : c.Email.Endereco,
                c.DataFundacao, c.DirigenteId,
                ctx.Membros.Where(m => m.Id == c.DirigenteId).Select(m => m.Nome).FirstOrDefault(),
                c.Ativa,
                ctx.Membros.Count(m => m.CongregacaoId == c.Id && m.Status == StatusMembro.Ativo)))
            .ToListAsync(ct);
    }
}

public class UsuarioQueries(AppDbContext ctx) : IUsuarioQueries
{
    public async Task<List<UsuarioResponse>> ListarAsync(Guid igrejaId, string? busca, Guid? somente, CancellationToken ct)
    {
        var q = ctx.Users.AsNoTracking().Where(u => u.IgrejaId == igrejaId);
        if (somente is not null) q = q.Where(u => u.Id == somente);
        if (!string.IsNullOrWhiteSpace(busca)) q = q.Where(u => u.Nome.Contains(busca.Trim()) || u.Email!.Contains(busca.Trim()));

        var usuarios = await q.OrderBy(u => u.Nome).Select(u => new
        {
            u.Id, u.Nome, u.Email, u.CongregacaoId, u.MembroId, u.Ativo, SenhaDefinida = u.PasswordHash != null, u.UltimoAcesso, u.DataCriacao,
            Congregacao = ctx.Congregacoes.Where(c => c.Id == u.CongregacaoId).Select(c => c.Nome).FirstOrDefault(),
            Membro = ctx.Membros.Where(m => m.Id == u.MembroId).Select(m => m.Nome).FirstOrDefault()
        }).ToListAsync(ct);

        var ids = usuarios.Select(u => u.Id).ToList();
        var perfis = await (from ur in ctx.UserRoles
                            join r in ctx.Roles on ur.RoleId equals r.Id
                            where ids.Contains(ur.UserId)
                            select new { ur.UserId, r.Name }).ToListAsync(ct);

        return usuarios.Select(u => new UsuarioResponse(
            u.Id, u.Nome, u.Email!, perfis.Where(p => p.UserId == u.Id).Select(p => p.Name!).OrderBy(n => n).ToList(),
            u.CongregacaoId, u.Congregacao, u.MembroId, u.Membro, u.Ativo, u.SenhaDefinida, u.UltimoAcesso, u.DataCriacao)).ToList();
    }
}
