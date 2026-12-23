using Aliance.Application.Common;
using Aliance.Domain.Enums;

namespace Aliance.Application.Membresia;

public sealed record CriarMembroRequest(
    Guid? CongregacaoId,
    string Nome,
    Sexo Sexo,
    DateOnly? DataNascimento,
    EstadoCivil? EstadoCivil,
    string? Cpf,
    string? Rg,
    string? Email,
    string? Telefone,
    EnderecoDto? Endereco,
    string? Profissao,
    string? Naturalidade,
    string? Observacoes,
    SituacaoMembro Situacao,
    DateOnly? DataConversao,
    DateOnly? DataBatismo,
    DateOnly? DataAdmissao,
    FormaAdmissao? FormaAdmissao,
    string? IgrejaOrigem,
    Guid? CargoEclesiasticoId,
    bool Dizimista,
    decimal? ValorReferenciaDizimo);

public sealed record DadosPessoaisRequest(
    string Nome,
    Sexo Sexo,
    DateOnly? DataNascimento,
    EstadoCivil? EstadoCivil,
    string? Cpf,
    string? Rg,
    string? Email,
    string? Telefone,
    EnderecoDto? Endereco,
    string? Profissao,
    string? Naturalidade,
    string? Observacoes);

public sealed record DadosEclesiasticosRequest(DateOnly? DataConversao, DateOnly? DataBatismo, DateOnly? DataAdmissao, FormaAdmissao? FormaAdmissao, string? IgrejaOrigem);
public sealed record AlterarSituacaoRequest(SituacaoMembro Situacao);
public sealed record AlterarStatusMembroRequest(StatusMembro Status, string? Motivo, DateOnly? Data);
public sealed record TransferirCongregacaoRequest(Guid CongregacaoId);
public sealed record DefinirCargoRequest(Guid? CargoEclesiasticoId);
public sealed record DefinirDizimistaRequest(bool Dizimista, decimal? ValorReferencia);
public sealed record RegistrarObservacaoRequest(string Descricao, DateOnly? Data);
public sealed record VinculoFamiliarRequest(Guid ParenteId, Parentesco Parentesco);

public sealed record FiltroMembros : Paginacao
{
    public string? Busca { get; init; }
    public Guid? CongregacaoId { get; init; }
    public SituacaoMembro? Situacao { get; init; }
    public StatusMembro? Status { get; init; }
    public Guid? CargoEclesiasticoId { get; init; }
    public bool? Dizimista { get; init; }
    public Sexo? Sexo { get; init; }
}

public sealed record MembroResumoResponse(
    Guid Id,
    string Nome,
    Sexo Sexo,
    DateOnly? DataNascimento,
    int? Idade,
    string? Telefone,
    string? Email,
    SituacaoMembro Situacao,
    StatusMembro Status,
    Guid CongregacaoId,
    string CongregacaoNome,
    string? CargoNome,
    bool Dizimista);

public sealed record MinisterioDoMembroResponse(Guid MinisterioId, string Ministerio, bool EhLider, IReadOnlyList<string> Funcoes, DateOnly DataEntrada);

public sealed record ClasseDoMembroResponse(Guid ClasseId, string Classe, bool Professor);

public sealed record FamiliarResponse(Guid MembroId, string Nome, Parentesco Parentesco, SituacaoMembro Situacao, StatusMembro Status, int? Idade);

public sealed record MembroResponse(
    Guid Id,
    Guid CongregacaoId,
    string CongregacaoNome,
    string Nome,
    Sexo Sexo,
    DateOnly? DataNascimento,
    int? Idade,
    EstadoCivil? EstadoCivil,
    string? Cpf,
    string? Rg,
    string? Email,
    string? Telefone,
    EnderecoDto? Endereco,
    string? Profissao,
    string? Naturalidade,
    string? Observacoes,
    SituacaoMembro Situacao,
    StatusMembro Status,
    DateOnly? DataConversao,
    DateOnly? DataBatismo,
    DateOnly? DataAdmissao,
    FormaAdmissao? FormaAdmissao,
    string? IgrejaOrigem,
    Guid? CargoEclesiasticoId,
    string? CargoNome,
    bool Dizimista,
    decimal? ValorReferenciaDizimo,
    DateTime DataCriacao,
    IReadOnlyList<FamiliarResponse> Familia,
    IReadOnlyList<MinisterioDoMembroResponse> Ministerios,
    IReadOnlyList<ClasseDoMembroResponse> ClassesEbd);

public sealed record MembroHistoricoResponse(Guid Id, TipoEventoMembro Tipo, DateOnly Data, string Descricao, DateTime RegistradoEm);

public sealed record AniversarianteResponse(Guid Id, string Nome, DateOnly DataNascimento, int Dia, int IdadeQueCompleta, string? Telefone, string? Email, string CongregacaoNome);

public sealed record CargoRequest(string Nome, int Ordem);
public sealed record CargoResponse(Guid Id, string Nome, int Ordem, bool Ativo, int MembrosAtivos);
