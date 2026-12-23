using Aliance.Domain.Entities.Membresia;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aliance.Infrastructure.Data.Configurations;

public class MembroConfiguration : EntityConfiguration<Membro>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Membro> b)
    {
        b.ToTable("membros");
        b.Property(x => x.Nome).HasMaxLength(200).IsRequired();
        b.Property(x => x.Rg).HasMaxLength(20);
        b.Property(x => x.Profissao).HasMaxLength(100);
        b.Property(x => x.Naturalidade).HasMaxLength(100);
        b.Property(x => x.Observacoes).HasMaxLength(2000);
        b.Property(x => x.IgrejaOrigem).HasMaxLength(200);
        b.OwnsEndereco(x => x.Endereco);

        b.HasIndex(x => new { x.IgrejaId, x.Cpf }).IsUnique();
        b.HasIndex(x => new { x.IgrejaId, x.Nome });
        b.HasIndex(x => new { x.IgrejaId, x.Status, x.Situacao });
        b.HasIndex(x => x.DataNascimento);

        b.HasOne(x => x.Congregacao).WithMany().HasForeignKey(x => x.CongregacaoId);
        b.HasOne(x => x.CargoEclesiastico).WithMany().HasForeignKey(x => x.CargoEclesiasticoId);
        b.HasMany(x => x.Historico).WithOne().HasForeignKey(h => h.MembroId).OnDelete(DeleteBehavior.Cascade);

        b.Ignore(x => x.Ativo);
    }
}

public class MembroHistoricoConfiguration : EntityConfiguration<MembroHistorico>
{
    protected override void ConfigureEntity(EntityTypeBuilder<MembroHistorico> b)
    {
        b.ToTable("membros_historico");
        b.Property(x => x.Descricao).HasMaxLength(1000).IsRequired();
        b.HasIndex(x => new { x.MembroId, x.Data });
    }
}

public class CargoEclesiasticoConfiguration : EntityConfiguration<CargoEclesiastico>
{
    protected override void ConfigureEntity(EntityTypeBuilder<CargoEclesiastico> b)
    {
        b.ToTable("cargos_eclesiasticos");
        b.Property(x => x.Nome).HasMaxLength(80).IsRequired();
        b.HasIndex(x => new { x.IgrejaId, x.Nome }).IsUnique();
    }
}

public class VinculoFamiliarConfiguration : EntityConfiguration<VinculoFamiliar>
{
    protected override void ConfigureEntity(EntityTypeBuilder<VinculoFamiliar> b)
    {
        b.ToTable("vinculos_familiares");
        b.HasIndex(x => new { x.MembroId, x.ParenteId }).IsUnique();
        b.HasOne<Membro>().WithMany().HasForeignKey(x => x.MembroId);
        b.HasOne(x => x.Parente).WithMany().HasForeignKey(x => x.ParenteId);
    }
}
