using Aliance.Domain.ValueObjects;

namespace Aliance.Application.Common;

public sealed record EnderecoDto(string Logradouro, string? Numero, string? Complemento, string? Bairro, string Cidade, string Estado, string? Cep)
{

    public static EnderecoDto? De(Endereco? e) =>
        e is null ? null : new EnderecoDto(e.Logradouro, e.Numero, e.Complemento, e.Bairro, e.Cidade, e.Estado, e.Cep);
}

public static class EnderecoDtoExtensions
{
    public static Endereco? ParaDominio(this EnderecoDto? dto) =>
        dto is null ? null : Endereco.Criar(dto.Logradouro, dto.Numero, dto.Complemento, dto.Bairro, dto.Cidade, dto.Estado, dto.Cep);
}

/// <summary>Item simples para combos e referências (id + nome).</summary>
public sealed record ItemDto(Guid Id, string Nome);

public sealed record AlterarStatusRequest(bool Ativo);
