using Aliance.Domain.Common;
using Aliance.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq.Expressions;

namespace Aliance.Infrastructure.Data.Configurations;

public abstract class EntityConfiguration<T> : IEntityTypeConfiguration<T> where T : EntityBase
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(e => e.Id);

        // Id gerado no domínio (Guid v7): EF não deve tentar gerar nem tratar como existente.
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.DataCriacao).IsRequired();

        if (typeof(ITenantEntity).IsAssignableFrom(typeof(T)))
            builder.HasIndex(nameof(ITenantEntity.IgrejaId));

        ConfigureEntity(builder);
    }

    protected abstract void ConfigureEntity(EntityTypeBuilder<T> builder);
}

internal static class ConfigurationExtensions
{
    /// <summary>Endereço como owned type (colunas endereco_* na própria tabela). Logradouro marca a presença.</summary>
    public static void OwnsEndereco<T>(this EntityTypeBuilder<T> builder, Expression<Func<T, Endereco?>> navegacao) where T : class
    {
        builder.OwnsOne(navegacao, e =>
        {
            e.Property(p => p.Logradouro).HasMaxLength(200).IsRequired();
            e.Property(p => p.Numero).HasMaxLength(20);
            e.Property(p => p.Complemento).HasMaxLength(100);
            e.Property(p => p.Bairro).HasMaxLength(100);
            e.Property(p => p.Cidade).HasMaxLength(100);
            e.Property(p => p.Estado).HasMaxLength(2);
            e.Property(p => p.Cep).HasMaxLength(9);
        });
    }
}
