using Aliance.Application.Common;

namespace Aliance.Application.Igrejas;

public sealed record AdministradorInicialRequest(string Nome, string Email, string? Senha);

public sealed record CriarIgrejaRequest(
    string Nome,
    string? NomeCurto,
    string? Cnpj,
    string? Email,
    string? Telefone,
    EnderecoDto? Endereco,
    string? LogoUrl,
    string? NomeSede,
    AdministradorInicialRequest Administrador);

public sealed record AtualizarIgrejaRequest(string Nome, string? NomeCurto, string? Cnpj, string? Email, string? Telefone, EnderecoDto? Endereco, string? LogoUrl);

public sealed record IgrejaResponse(
    Guid Id,
    string Nome,
    string? NomeCurto,
    string? Cnpj,
    string? Email,
    string? Telefone,
    EnderecoDto? Endereco,
    string? LogoUrl,
    bool Ativa,
    DateTime DataCriacao,
    int Congregacoes);

public sealed record CriarIgrejaResponse(IgrejaResponse Igreja, Guid SedeId, Guid AdministradorId, bool ConviteEnviado);

public sealed record CongregacaoRequest(string Nome, EnderecoDto? Endereco, string? Telefone, string? Email, DateOnly? DataFundacao);

public sealed record DefinirDirigenteRequest(Guid? MembroId);

public sealed record CongregacaoResponse(
    Guid Id,
    string Nome,
    bool EhSede,
    EnderecoDto? Endereco,
    string? Telefone,
    string? Email,
    DateOnly? DataFundacao,
    Guid? DirigenteId,
    string? DirigenteNome,
    bool Ativa,
    int MembrosAtivos);
