using Aliance.Application.Common;
using Aliance.Application.Membresia;
using Aliance.Domain.Enums;
using Aliance.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using static Aliance.Infrastructure.Data.Queries.QueryHelpers;

namespace Aliance.Infrastructure.Data.Queries;

public class MembroQueries(AppDbContext ctx) : IMembroQueries
{
    public async Task<PagedResult<MembroResumoResponse>> ListarAsync(FiltroMembros f, Guid? congregacaoEscopo, DateOnly hoje, CancellationToken ct)
    {
        var q = ctx.Membros.AsNoTracking();

        if (congregacaoEscopo is not null) q = q.Where(m => m.CongregacaoId == congregacaoEscopo);
        if (f.Situacao is not null) q = q.Where(m => m.Situacao == f.Situacao);
        if (f.Status is not null) q = q.Where(m => m.Status == f.Status);
        if (f.CargoEclesiasticoId is not null) q = q.Where(m => m.CargoEclesiasticoId == f.CargoEclesiasticoId);
        if (f.Dizimista is not null) q = q.Where(m => m.Dizimista == f.Dizimista);
        if (f.Sexo is not null) q = q.Where(m => m.Sexo == f.Sexo);

        if (!string.IsNullOrWhiteSpace(f.Busca))
        {
            var busca = f.Busca.Trim();
            var digitos = new string(busca.Where(char.IsDigit).ToArray());
            Cpf? cpf = null;
            if (digitos.Length == 11)
                try { cpf = Cpf.Criar(digitos); } catch (Domain.Common.DomainException) { }

            q = cpf is null ? q.Where(m => m.Nome.Contains(busca)) : q.Where(m => m.Cpf == cpf || m.Nome.Contains(busca));
        }

        var total = await q.CountAsync(ct);
        var itens = await q.OrderBy(m => m.Nome).Skip(f.Pular).Take(f.TamanhoPagina)
            .Select(m => new
            {
                m.Id, m.Nome, m.Sexo, m.DataNascimento, m.Telefone, m.Email, m.Situacao, m.Status, m.CongregacaoId,
                Congregacao = m.Congregacao.Nome, Cargo = m.CargoEclesiastico != null ? m.CargoEclesiastico.Nome : null, m.Dizimista
            })
            .ToListAsync(ct);

        return new PagedResult<MembroResumoResponse>(itens.Select(m => new MembroResumoResponse(
            m.Id, m.Nome, m.Sexo, m.DataNascimento, Idade(m.DataNascimento, hoje), m.Telefone?.Numero, m.Email?.Endereco,
            m.Situacao, m.Status, m.CongregacaoId, m.Congregacao, m.Cargo, m.Dizimista)).ToList(), f.Pagina, f.TamanhoPagina, total);
    }

    public async Task<MembroResponse?> ObterAsync(Guid id, DateOnly hoje, CancellationToken ct)
    {
        var m = await ctx.Membros.AsNoTracking()
            .Include(x => x.Congregacao).Include(x => x.CargoEclesiastico)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (m is null)
            return null;

        var familia = await FamiliaAsync(id, hoje, ct);

        var ministerios = await ctx.MinisteriosIntegrantes.AsNoTracking()
            .Where(i => i.MembroId == id && i.Ativo)
            .Select(i => new { i.MinisterioId, i.Ministerio.Nome, i.EhLider, Funcoes = i.Funcoes.Select(f => f.Nome).ToList(), i.DataEntrada })
            .ToListAsync(ct);

        var alunoEm = await ctx.MatriculasEbd.AsNoTracking().Where(x => x.MembroId == id && x.Ativa)
            .Join(ctx.ClassesEbd, x => x.ClasseEbdId, c => c.Id, (x, c) => new ClasseDoMembroResponse(c.Id, c.Nome, false))
            .ToListAsync(ct);

        var professorEm = await ctx.ClassesEbd.AsNoTracking().Where(c => c.Ativa && c.Professores.Any(p => p.Id == id))
            .Select(c => new ClasseDoMembroResponse(c.Id, c.Nome, true)).ToListAsync(ct);

        return new MembroResponse(
            m.Id, m.CongregacaoId, m.Congregacao.Nome, m.Nome, m.Sexo, m.DataNascimento, m.Idade(hoje), m.EstadoCivil,
            m.Cpf?.Valor, m.Rg, m.Email?.Endereco, m.Telefone?.Numero, EnderecoDto.De(m.Endereco), m.Profissao, m.Naturalidade,
            m.Observacoes, m.Situacao, m.Status, m.DataConversao, m.DataBatismo, m.DataAdmissao, m.FormaAdmissao, m.IgrejaOrigem,
            m.CargoEclesiasticoId, m.CargoEclesiastico?.Nome, m.Dizimista, m.ValorReferenciaDizimo, m.DataCriacao,
            familia,
            ministerios.Select(x => new MinisterioDoMembroResponse(x.MinisterioId, x.Nome, x.EhLider, x.Funcoes, x.DataEntrada)).ToList(),
            [.. professorEm, .. alunoEm]);
    }

    public Task<List<MembroHistoricoResponse>> HistoricoAsync(Guid membroId, CancellationToken ct) =>
        ctx.MembrosHistorico.AsNoTracking().Where(h => h.MembroId == membroId)
            .OrderByDescending(h => h.Data).ThenByDescending(h => h.DataCriacao)
            .Select(h => new MembroHistoricoResponse(h.Id, h.Tipo, h.Data, h.Descricao, h.DataCriacao))
            .ToListAsync(ct);

    public async Task<List<FamiliarResponse>> FamiliaAsync(Guid membroId, DateOnly hoje, CancellationToken ct)
    {
        var lista = await ctx.VinculosFamiliares.AsNoTracking().Where(v => v.MembroId == membroId)
            .Select(v => new { v.ParenteId, v.Parente.Nome, v.Parentesco, v.Parente.Situacao, v.Parente.Status, v.Parente.DataNascimento })
            .ToListAsync(ct);

        return lista.OrderBy(v => v.Parentesco).ThenBy(v => v.Nome)
            .Select(v => new FamiliarResponse(v.ParenteId, v.Nome, v.Parentesco, v.Situacao, v.Status, Idade(v.DataNascimento, hoje)))
            .ToList();
    }

    public async Task<List<AniversarianteResponse>> AniversariantesAsync(int mes, int? dia, Guid? congregacaoId, int ano, CancellationToken ct)
    {
        var q = ctx.Membros.AsNoTracking().Where(m => m.Status == StatusMembro.Ativo && m.DataNascimento != null && m.DataNascimento.Value.Month == mes);
        if (dia is not null) q = q.Where(m => m.DataNascimento!.Value.Day == dia);
        if (congregacaoId is not null) q = q.Where(m => m.CongregacaoId == congregacaoId);

        var lista = await q.Select(m => new { m.Id, m.Nome, Nascimento = m.DataNascimento!.Value, m.Telefone, m.Email, Congregacao = m.Congregacao.Nome })
            .ToListAsync(ct);

        return lista.OrderBy(m => m.Nascimento.Day).ThenBy(m => m.Nome)
            .Select(m => new AniversarianteResponse(m.Id, m.Nome, m.Nascimento, m.Nascimento.Day, ano - m.Nascimento.Year,
                m.Telefone?.Numero, m.Email?.Endereco, m.Congregacao))
            .ToList();
    }

    public Task<List<CargoResponse>> CargosAsync(bool incluirInativos, CancellationToken ct) =>
        ctx.CargosEclesiasticos.AsNoTracking().Where(c => incluirInativos || c.Ativo)
            .OrderBy(c => c.Ordem).ThenBy(c => c.Nome)
            .Select(c => new CargoResponse(c.Id, c.Nome, c.Ordem, c.Ativo,
                ctx.Membros.Count(m => m.CargoEclesiasticoId == c.Id && m.Status == StatusMembro.Ativo)))
            .ToListAsync(ct);

    public async Task<bool> PossuiVinculosAsync(Guid id, CancellationToken ct) =>
        await ctx.Contribuicoes.AnyAsync(x => x.MembroId == id, ct)
        || await ctx.EscalasItens.AnyAsync(x => x.MembroId == id, ct)
        || await ctx.MinisteriosIntegrantes.AnyAsync(x => x.MembroId == id, ct)
        || await ctx.MatriculasEbd.AnyAsync(x => x.MembroId == id, ct)
        || await ctx.PresencasEbd.AnyAsync(x => x.MembroId == id, ct)
        || await ctx.ClassesEbd.AnyAsync(c => c.Professores.Any(p => p.Id == id), ct)
        || await ctx.VinculosFamiliares.AnyAsync(x => x.MembroId == id || x.ParenteId == id, ct)
        || await ctx.Cultos.AnyAsync(c => c.PregadorId == id || c.DirigenteId == id, ct)
        || await ctx.CultosMusicas.AnyAsync(c => c.MinistranteId == id, ct)
        || await ctx.CultosVisitantes.AnyAsync(v => v.MembroId == id, ct)
        || await ctx.Congregacoes.AnyAsync(c => c.DirigenteId == id, ct)
        || await ctx.Indisponibilidades.AnyAsync(i => i.MembroId == id, ct)
        || await ctx.Users.AnyAsync(u => u.MembroId == id, ct);
}
