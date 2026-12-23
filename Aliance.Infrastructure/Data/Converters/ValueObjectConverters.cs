using Aliance.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Aliance.Infrastructure.Data.Converters;

/// <summary>O MySQL não guarda o fuso: marca como UTC na leitura, para o JSON sair com "Z".</summary>
public class UtcConverter() : ValueConverter<DateTime, DateTime>(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

public class CpfConverter() : ValueConverter<Cpf, string>(v => v.Valor, v => Cpf.Criar(v));
public class CnpjConverter() : ValueConverter<Cnpj, string>(v => v.Valor, v => Cnpj.Criar(v));
public class EmailConverter() : ValueConverter<Email, string>(v => v.Endereco, v => Email.Criar(v));
public class TelefoneConverter() : ValueConverter<Telefone, string>(v => v.Numero, v => Telefone.Criar(v));
