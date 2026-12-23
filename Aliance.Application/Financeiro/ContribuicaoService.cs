using Aliance.Application.Common;
using Aliance.Application.Documentos;
using Aliance.Application.Emails;
using Aliance.Domain.Common;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Financeiro;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Enums;
using Aliance.Domain.Repositories;

namespace Aliance.Application.Financeiro;

public interface IContribuicaoService
{
    Task<Result<ContribuicaoResponse>> RegistrarAsync(RegistrarContribuicaoRequest request, CancellationToken ct);
    Task<Result<ListaContribuicoesResponse>> ListarAsync(FiltroContribuicoes filtro, CancellationToken ct);
    Task<Result<ContribuicaoResponse>> ObterAsync(Guid id, CancellationToken ct);
    Task<Result<ContribuicaoResponse>> EstornarAsync(Guid id, EstornarContribuicaoRequest request, CancellationToken ct);
    Task<Result<bool>> EnviarReciboAsync(Guid id, CancellationToken ct);
    Task<ArquivoResponse> ReciboPdfAsync(Guid id, CancellationToken ct);
    Task<Result<ResumoFinanceiroResponse>> ResumoAsync(DateOnly? de, DateOnly? ate, Guid? congregacaoId, CancellationToken ct);
    Task<Result<List<RegularidadeDizimistaResponse>>> RegularidadeAsync(int? ano, Guid? congregacaoId, CancellationToken ct);

    Task<Result<FinanceiroMembroResponse>> FinanceiroMembroAsync(Guid membroId, int? ano, CancellationToken ct);
    Task<ArquivoResponse> InformeAnualPdfAsync(Guid membroId, int ano, CancellationToken ct);
}

public class ContribuicaoService(
    IContribuicaoRepository contribuicoes,
    IRepository<Membro> membros,
    IRepository<Culto> cultos,
    IRepository<Congregacao> congregacoes,
    IRepository<Igreja> igrejas,
    IContribuicaoQueries queries,
    IPdfGenerator pdf,
    IEmailService emailService,
    IMarcaService marcaService,
    IUnitOfWork uow,
    ICurrentUser currentUser) : IContribuicaoService
{
    public async Task<Result<ContribuicaoResponse>> RegistrarAsync(RegistrarContribuicaoRequest request, CancellationToken ct)
    {
        var igrejaId = currentUser.IgrejaAtual();
        var membro = await membros.ObterOpcionalAsync(request.MembroId, "Membro", ct);
        var culto = await cultos.ObterOpcionalAsync(request.CultoId, "Culto", ct);

        if (culto?.Status == StatusCulto.Cancelado)
            throw new DomainException("Não é possível lançar contribuição em um culto cancelado.");

        // Congregação: a informada; senão a do culto; senão a do membro (respeitando a restrição do usuário).
        var congregacaoId = currentUser.CongregacaoParaCadastro(request.CongregacaoId ?? culto?.CongregacaoId ?? membro?.CongregacaoId);
        var congregacao = await congregacoes.ObterOuFalharAsync(congregacaoId, "Congregação", ct);

        if (culto is not null && culto.CongregacaoId != congregacao.Id)
            throw new DomainException("O culto informado é de outra congregação.");

        var data = request.Data ?? FusoBrasilia.Hoje;
        var numero = await contribuicoes.ProximoNumeroAsync(igrejaId, ct);

        var contribuicao = new Contribuicao(igrejaId, numero, congregacao.Id, membro, request.NomeContribuinte, request.Tipo,
            request.Valor, data, request.Competencia, request.FormaPagamento, culto?.Id, request.Descricao);

        contribuicoes.Adicionar(contribuicao);
        await uow.CommitAsync(ct);

        if (request.EnviarRecibo && membro?.Email is not null)
            await EnviarReciboAsync(contribuicao, membro, congregacao.Nome, ct);

        return await ObterAsync(contribuicao.Id, ct);
    }

    public async Task<Result<ListaContribuicoesResponse>> ListarAsync(FiltroContribuicoes filtro, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.ListarAsync(filtro, currentUser.CongregacaoEscopo(filtro.CongregacaoId), ct);
    }

    public async Task<Result<ContribuicaoResponse>> ObterAsync(Guid id, CancellationToken ct)
    {
        var contribuicao = await queries.ObterAsync(id, ct) ?? throw new NaoEncontradoException("Contribuição");
        currentUser.ValidarCongregacao(contribuicao.CongregacaoId);
        return contribuicao;
    }

    public async Task<Result<ContribuicaoResponse>> EstornarAsync(Guid id, EstornarContribuicaoRequest request, CancellationToken ct)
    {
        var contribuicao = await contribuicoes.ObterOuFalharAsync(id, "Contribuição", ct);
        currentUser.ValidarCongregacao(contribuicao.CongregacaoId);
        contribuicao.Estornar(request.Motivo);
        await uow.CommitAsync(ct);
        return await ObterAsync(id, ct);
    }

    public async Task<Result<bool>> EnviarReciboAsync(Guid id, CancellationToken ct)
    {
        var contribuicao = await contribuicoes.ObterOuFalharAsync(id, "Contribuição", ct);
        currentUser.ValidarCongregacao(contribuicao.CongregacaoId);

        if (contribuicao.Status == StatusContribuicao.Estornada)
            throw new DomainException("Não é possível enviar recibo de contribuição estornada.");

        var membro = contribuicao.MembroId is { } membroId ? await membros.ObterPorIdAsync(membroId, ct) : null;
        if (membro?.Email is null)
            throw new DomainException("A contribuição não tem membro com e-mail cadastrado.");

        var congregacao = await congregacoes.ObterOuFalharAsync(contribuicao.CongregacaoId, "Congregação", ct);
        var enviado = await EnviarReciboAsync(contribuicao, membro, congregacao.Nome, ct);

        return enviado ? true : Result<bool>.Failure(new ErrorDto(CodigosErro.Interno, "Não foi possível enviar o recibo agora. Tente novamente."));
    }

    public async Task<ArquivoResponse> ReciboPdfAsync(Guid id, CancellationToken ct)
    {
        var c = (await ObterAsync(id, ct)).Data!;
        var membro = c.MembroId is { } membroId ? await membros.ObterPorIdAsync(membroId, ct) : null;

        var bytes = pdf.Recibo(new ReciboPdf(
            await CabecalhoAsync(ct),
            c.Numero,
            c.MembroNome ?? c.NomeContribuinte ?? "Contribuinte anônimo",
            membro?.Cpf?.Valor,
            Rotulos.Tipo(c.Tipo),
            c.Valor,
            Extenso.Reais(c.Valor),
            c.Data,
            Rotulos.Competencia(c.Competencia),
            Rotulos.Forma(c.FormaPagamento),
            c.CongregacaoNome,
            c.Descricao,
            c.Status == StatusContribuicao.Estornada,
            FusoBrasilia.Agora));

        return new ArquivoResponse(bytes, $"recibo-{c.Numero}.pdf", "application/pdf");
    }

    public async Task<Result<ResumoFinanceiroResponse>> ResumoAsync(DateOnly? de, DateOnly? ate, Guid? congregacaoId, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        var hoje = FusoBrasilia.Hoje;
        var inicio = de ?? new DateOnly(hoje.Year, hoje.Month, 1);
        var fim = ate ?? inicio.AddMonths(1).AddDays(-1);

        if (fim < inicio)
            throw new DomainException("A data final deve ser igual ou posterior à inicial.");

        return await queries.ResumoAsync(inicio, fim, currentUser.CongregacaoEscopo(congregacaoId), ct);
    }

    public async Task<Result<List<RegularidadeDizimistaResponse>>> RegularidadeAsync(int? ano, Guid? congregacaoId, CancellationToken ct)
    {
        currentUser.IgrejaAtual();
        return await queries.RegularidadeAsync(ano ?? FusoBrasilia.Hoje.Year, currentUser.CongregacaoEscopo(congregacaoId), ct);
    }

    public async Task<Result<FinanceiroMembroResponse>> FinanceiroMembroAsync(Guid membroId, int? ano, CancellationToken ct)
    {
        var membro = await membros.ObterOuFalharAsync(membroId, "Membro", ct);
        currentUser.ValidarCongregacao(membro.CongregacaoId);
        return await queries.FinanceiroMembroAsync(membroId, ano ?? FusoBrasilia.Hoje.Year, ct) ?? throw new NaoEncontradoException("Membro");
    }

    public async Task<ArquivoResponse> InformeAnualPdfAsync(Guid membroId, int ano, CancellationToken ct)
    {
        var membro = await membros.ObterOuFalharAsync(membroId, "Membro", ct);
        currentUser.ValidarCongregacao(membro.CongregacaoId);

        if (ano < 2000 || ano > FusoBrasilia.Hoje.Year)
            throw new DomainException("Ano inválido.");

        var itens = await queries.ItensInformeAsync(membroId, ano, ct);
        if (itens.Count == 0)
            throw new DomainException($"O membro não tem contribuições confirmadas em {ano}.");

        var bytes = pdf.InformeAnual(new InformeAnualPdf(await CabecalhoAsync(ct), ano, membro.Nome, membro.Cpf?.Valor, itens,
            itens.Sum(i => i.Valor), FusoBrasilia.Agora));

        var nome = new string(membro.Nome.ToLowerInvariant().Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
        return new ArquivoResponse(bytes, $"informe-contribuicoes-{ano}-{nome}.pdf", "application/pdf");
    }

    private async Task<bool> EnviarReciboAsync(Contribuicao c, Membro membro, string congregacao, CancellationToken ct)
    {
        var marca = await marcaService.ObterAsync(c.IgrejaId, ct);
        var dados = new EmailTemplates.DadosRecibo(c.Numero, Rotulos.Tipo(c.Tipo), c.Valor, c.Data, Rotulos.Forma(c.FormaPagamento),
            Rotulos.Competencia(c.Competencia), congregacao);

        return await emailService.EnviarAsync(
            EmailTemplates.ReciboContribuicao(marca, membro.Email!.Endereco, membro.Nome, dados),
            new EmailContexto(c.IgrejaId, CategoriaEmail.ReciboContribuicao, c.Id), ct);
    }

    private async Task<CabecalhoIgreja> CabecalhoAsync(CancellationToken ct)
    {
        var igreja = await igrejas.ObterOuFalharAsync(currentUser.IgrejaAtual(), "Igreja", ct);
        var e = igreja.Endereco;
        var endereco = e is null ? null : $"{e.Logradouro}{(e.Numero is null ? "" : $", {e.Numero}")}{(e.Bairro is null ? "" : $" - {e.Bairro}")} · {e.Cidade}/{e.Estado}{(e.Cep is null ? "" : $" · CEP {e.Cep}")}";
        var contato = string.Join(" · ", new[] { igreja.Telefone?.Numero, igreja.Email?.Endereco }.Where(x => x is not null));
        return new CabecalhoIgreja(igreja.Nome, igreja.Cnpj?.Valor, endereco, contato.Length == 0 ? null : contato);
    }
}
