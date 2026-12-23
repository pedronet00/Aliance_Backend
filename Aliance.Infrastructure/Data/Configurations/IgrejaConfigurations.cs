using Aliance.Domain.Entities.Identity;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Membresia;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aliance.Infrastructure.Data.Configurations;

public class IgrejaConfiguration : EntityConfiguration<Igreja>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Igreja> b)
    {
        b.ToTable("igrejas");
        b.Property(x => x.Nome).HasMaxLength(200).IsRequired();
        b.Property(x => x.NomeCurto).HasMaxLength(80);
        b.HasIndex(x => x.Cnpj).IsUnique();
        b.OwnsEndereco(x => x.Endereco);
        b.Ignore(x => x.NomeExibicao);
        b.HasMany(x => x.Congregacoes).WithOne(c => c.Igreja).HasForeignKey(c => c.IgrejaId);
    }
}

public class CongregacaoConfiguration : EntityConfiguration<Congregacao>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Congregacao> b)
    {
        b.ToTable("congregacoes");
        b.Property(x => x.Nome).HasMaxLength(150).IsRequired();
        b.HasIndex(x => new { x.IgrejaId, x.Nome }).IsUnique();
        b.OwnsEndereco(x => x.Endereco);
        b.HasOne<Membro>().WithMany().HasForeignKey(x => x.DirigenteId);
    }
}

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.Property(x => x.Nome).HasMaxLength(150).IsRequired();
        b.HasIndex(x => x.IgrejaId);
        b.HasIndex(x => x.MembroId);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> b)
    {
        b.ToTable("refresh_tokens");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
        b.HasIndex(x => x.TokenHash).IsUnique();
        b.HasIndex(x => x.UserId);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        b.Ignore(x => x.Valido);
    }
}
