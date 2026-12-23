using Aliance.Application.Common;
using Aliance.Application.Ebd;
using Aliance.Domain.Entities.Ebd;
using Microsoft.EntityFrameworkCore;
using static Aliance.Infrastructure.Data.Queries.QueryHelpers;

namespace Aliance.Infrastructure.Data.Queries;

public class EbdQueries(AppDbContext ctx) : IEbdQueries
{
    public async Task<List<PeriodoResponse>> PeriodosAsync(DateOnly hoje, CancellationToken ct)
    {
        var periodos = await ctx.PeriodosEbd.AsNoTracking().Include(p => p.Licoes).OrderByDescending(p => p.Inicio).ToListAsync(ct);

        return periodos.Select(p => new PeriodoResponse(p.Id, p.Titulo, p.Revista, p.Tema, p.Inicio, p.Fim, p.Inicio <= hoje && p.Fim >= hoje,
            p.Licoes.OrderBy(l => l.Numero).Select(l => new LicaoResponse(l.Id, l.Numero, l.Titulo, l.Data, l.TextoAureo)).ToList())).ToList();
    }

    public Task<List<ClasseResumoResponse>> ClassesAsync(Guid? congregacaoId, bool incluirInativas, CancellationToken ct) =>
        ctx.ClassesEbd.AsNoTracking()
            .Where(c => (congregacaoId == null || c.CongregacaoId == congregacaoId) && (incluirInativas || c.Ativa))
            .OrderBy(c => c.Congregacao.Nome).ThenBy(c => c.IdadeMinima).ThenBy(c => c.Nome)
            .Select(c => new ClasseResumoResponse(c.Id, c.Nome, c.CongregacaoId, c.Congregacao.Nome, c.IdadeMinima, c.IdadeMaxima,
                c.Local != null ? c.Local.Nome : null, c.Ativa,
                c.Professores.OrderBy(p => p.Nome).Select(p => p.Nome).ToList(),
                c.Matriculas.Count(m => m.Ativa)))
            .ToListAsync(ct);

    public async Task<ClasseResponse?> ClasseAsync(Guid id, DateOnly hoje, CancellationToken ct)
    {
        var c = await ctx.ClassesEbd.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id, x.Nome, x.CongregacaoId, Congregacao = x.Congregacao.Nome, x.IdadeMinima, x.IdadeMaxima, x.LocalId,
                Local = x.Local != null ? x.Local.Nome : null, x.Ativa,
                Professores = x.Professores.OrderBy(p => p.Nome).Select(p => new ItemDto(p.Id, p.Nome)).ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (c is null)
            return null;

        var alunos = await ctx.MatriculasEbd.AsNoTracking().Where(m => m.ClasseEbdId == id && m.Ativa)
            .Select(m => new { m.MembroId, m.Membro.Nome, m.Membro.DataNascimento, m.Membro.Telefone, m.DataMatricula })
            .ToListAsync(ct);

        return new ClasseResponse(c.Id, c.Nome, c.CongregacaoId, c.Congregacao, c.IdadeMinima, c.IdadeMaxima, c.LocalId, c.Local, c.Ativa, c.Professores,
            alunos.OrderBy(a => a.Nome).Select(a => new AlunoResponse(a.MembroId, a.Nome, Idade(a.DataNascimento, hoje), a.Telefone?.Numero, a.DataMatricula)).ToList());
    }

    public Task<List<AulaResumoResponse>> AulasAsync(Guid? classeId, Guid? congregacaoId, DateOnly de, DateOnly ate, CancellationToken ct) =>
        ctx.AulasEbd.AsNoTracking()
            .Where(a => a.Data >= de && a.Data <= ate && (classeId == null || a.ClasseEbdId == classeId)
                && (congregacaoId == null || a.ClasseEbd.CongregacaoId == congregacaoId))
            .OrderByDescending(a => a.Data).ThenBy(a => a.ClasseEbd.Nome)
            .Select(a => new AulaResumoResponse(a.Id, a.ClasseEbdId, a.ClasseEbd.Nome, a.Data,
                a.LicaoEbd != null ? a.LicaoEbd.Numero + " - " + a.LicaoEbd.Titulo : null,
                a.Presencas.Count(p => p.Presente), a.Visitantes, a.Oferta))
            .ToListAsync(ct);

    public async Task<AulaResponse?> AulaAsync(Guid id, CancellationToken ct)
    {
        var a = await ctx.AulasEbd.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id, x.ClasseEbdId, Classe = x.ClasseEbd.Nome, x.Data, x.LicaoEbdId,
                Licao = x.LicaoEbd != null ? x.LicaoEbd.Numero + " - " + x.LicaoEbd.Titulo : null,
                x.ProfessorId, Professor = x.Professor != null ? x.Professor.Nome : null,
                x.Visitantes, x.Oferta, x.Observacoes,
                Presencas = x.Presencas.Select(p => new { p.MembroId, p.Membro.Nome, p.Presente, p.TrouxeBiblia, p.TrouxeRevista }).ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (a is null)
            return null;

        // Matriculados na data da aula sem registro na chamada aparecem como ausentes.
        var matriculados = await MatriculasEm(a.Data).Where(m => m.ClasseEbdId == a.ClasseEbdId)
            .Select(m => new { m.MembroId, m.Membro.Nome }).Distinct().ToListAsync(ct);

        var chamada = a.Presencas.Select(p => new ChamadaResponse(p.MembroId, p.Nome, p.Presente, p.TrouxeBiblia, p.TrouxeRevista))
            .Concat(matriculados.Where(m => a.Presencas.All(p => p.MembroId != m.MembroId)).Select(m => new ChamadaResponse(m.MembroId, m.Nome, false, false, false)))
            .OrderBy(c => c.Nome).ToList();

        var presentes = chamada.Count(c => c.Presente);
        return new AulaResponse(a.Id, a.ClasseEbdId, a.Classe, a.Data, a.LicaoEbdId, a.Licao, a.ProfessorId, a.Professor,
            chamada.Count, presentes, chamada.Count - presentes, a.Visitantes,
            chamada.Count(c => c.TrouxeBiblia), chamada.Count(c => c.TrouxeRevista), a.Oferta, a.Observacoes, chamada);
    }

    public async Task<RelatorioDomingoResponse> RelatorioDomingoAsync(DateOnly data, Guid? congregacaoId, CancellationToken ct)
    {
        // Classe desativada depois continua aparecendo nos domingos em que teve aula.
        var classes = await ctx.ClassesEbd.AsNoTracking()
            .Where(c => (congregacaoId == null || c.CongregacaoId == congregacaoId)
                && (c.Ativa || ctx.AulasEbd.Any(a => a.ClasseEbdId == c.Id && a.Data == data)))
            .OrderBy(c => c.Congregacao.Nome).ThenBy(c => c.IdadeMinima).ThenBy(c => c.Nome)
            .Select(c => new { c.Id, c.Nome, c.CongregacaoId, Congregacao = c.Congregacao.Nome })
            .ToListAsync(ct);

        var ids = classes.Select(c => c.Id).ToList();

        var aulas = (await ctx.AulasEbd.AsNoTracking().Where(a => a.Data == data && ids.Contains(a.ClasseEbdId))
            .Select(a => new
            {
                a.ClasseEbdId, a.Visitantes, a.Oferta,
                Chamada = a.Presencas.Select(p => new { p.MembroId, p.Presente, p.TrouxeBiblia, p.TrouxeRevista }).ToList()
            })
            .ToListAsync(ct)).ToDictionary(a => a.ClasseEbdId);

        var matriculas = (await MatriculasEm(data).Where(m => ids.Contains(m.ClasseEbdId))
            .Select(m => new { m.ClasseEbdId, m.MembroId }).ToListAsync(ct)).ToLookup(m => m.ClasseEbdId, m => m.MembroId);

        var linhas = classes.Select(c =>
        {
            var aula = aulas.GetValueOrDefault(c.Id);
            if (aula is null)
                return new ClasseNoDomingoResponse(c.Id, c.Nome, c.CongregacaoId, c.Congregacao, false, matriculas[c.Id].Distinct().Count(), 0, 0, 0, 0, 0, 0);

            var matriculados = matriculas[c.Id].Union(aula.Chamada.Select(p => p.MembroId)).Count();
            var presentes = aula.Chamada.Count(p => p.Presente);
            return new ClasseNoDomingoResponse(c.Id, c.Nome, c.CongregacaoId, c.Congregacao, true, matriculados, presentes, matriculados - presentes,
                aula.Visitantes, aula.Chamada.Count(p => p.TrouxeBiblia), aula.Chamada.Count(p => p.TrouxeRevista), aula.Oferta);
        }).ToList();

        var comAula = linhas.Where(l => l.AulaRegistrada).ToList();
        return new RelatorioDomingoResponse(data, linhas,
            linhas.Sum(l => l.Matriculados), linhas.Sum(l => l.Presentes), linhas.Sum(l => l.Ausentes), linhas.Sum(l => l.Visitantes),
            linhas.Sum(l => l.Biblias), linhas.Sum(l => l.Revistas), linhas.Sum(l => l.Oferta),
            Percentual(comAula.Sum(l => l.Presentes), comAula.Sum(l => l.Matriculados)));
    }

    /// <summary>Matrículas vigentes na data (mesma regra de MatriculaEbd.VigenteEm).</summary>
    private IQueryable<MatriculaEbd> MatriculasEm(DateOnly data) =>
        ctx.MatriculasEbd.AsNoTracking().Where(m => m.DataMatricula <= data && (m.DataSaida == null || m.DataSaida > data));

    public async Task<List<FrequenciaAlunoResponse>> FrequenciaAsync(Guid classeId, DateOnly de, DateOnly ate, CancellationToken ct)
    {
        var aulas = await ctx.AulasEbd.AsNoTracking().Where(a => a.ClasseEbdId == classeId && a.Data >= de && a.Data <= ate)
            .OrderBy(a => a.Data).Select(a => new { a.Id, a.Data }).ToListAsync(ct);

        var alunos = await ctx.MatriculasEbd.AsNoTracking().Where(m => m.ClasseEbdId == classeId && m.Ativa)
            .Select(m => new { m.MembroId, m.Membro.Nome, m.DataMatricula }).ToListAsync(ct);

        var aulaIds = aulas.Select(a => a.Id).ToList();
        var chamadas = await ctx.PresencasEbd.AsNoTracking().Where(p => aulaIds.Contains(p.AulaEbdId))
            .Select(p => new { p.AulaEbdId, p.MembroId, p.Presente }).ToListAsync(ct);
        var naChamada = chamadas.Select(p => (p.AulaEbdId, p.MembroId)).ToHashSet();
        var presentes = chamadas.Where(p => p.Presente).Select(p => (p.AulaEbdId, p.MembroId)).ToHashSet();

        return alunos.Select(aluno =>
        {
            // Contam as aulas desde a matrícula e as anteriores em que o aluno está na chamada (lançamento retroativo).
            var aulasDoAluno = aulas.Where(a => a.Data >= aluno.DataMatricula || naChamada.Contains((a.Id, aluno.MembroId))).ToList();
            var presencasDoAluno = aulasDoAluno.Count(a => presentes.Contains((a.Id, aluno.MembroId)));
            var faltasSeguidas = aulasDoAluno.AsEnumerable().Reverse().TakeWhile(a => !presentes.Contains((a.Id, aluno.MembroId))).Count();

            return new FrequenciaAlunoResponse(aluno.MembroId, aluno.Nome, aulasDoAluno.Count, presencasDoAluno,
                Percentual(presencasDoAluno, aulasDoAluno.Count), faltasSeguidas);
        }).OrderBy(f => f.Nome).ToList();
    }
}
