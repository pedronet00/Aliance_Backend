using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Entities.Ministerios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aliance.Infrastructure.Data.Configurations;

public class MinisterioConfiguration : EntityConfiguration<Ministerio>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Ministerio> b)
    {
        b.ToTable("ministerios");
        b.Property(x => x.Nome).HasMaxLength(100).IsRequired();
        b.HasOne(x => x.Congregacao).WithMany().HasForeignKey(x => x.CongregacaoId);
        b.HasMany(x => x.Funcoes).WithOne().HasForeignKey(f => f.MinisterioId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Integrantes).WithOne(i => i.Ministerio).HasForeignKey(i => i.MinisterioId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class FuncaoMinisterioConfiguration : EntityConfiguration<FuncaoMinisterio>
{
    protected override void ConfigureEntity(EntityTypeBuilder<FuncaoMinisterio> b)
    {
        b.ToTable("ministerios_funcoes");
        b.Property(x => x.Nome).HasMaxLength(80).IsRequired();
    }
}

public class MinisterioIntegranteConfiguration : EntityConfiguration<MinisterioIntegrante>
{
    protected override void ConfigureEntity(EntityTypeBuilder<MinisterioIntegrante> b)
    {
        b.ToTable("ministerios_integrantes");
        b.HasIndex(x => new { x.MinisterioId, x.MembroId });
        b.HasOne(x => x.Membro).WithMany().HasForeignKey(x => x.MembroId);
        b.HasMany(x => x.Funcoes).WithMany().UsingEntity(
            "ministerios_integrantes_funcoes",
            l => l.HasOne(typeof(FuncaoMinisterio)).WithMany().HasForeignKey("funcao_id").OnDelete(DeleteBehavior.Cascade),
            r => r.HasOne(typeof(MinisterioIntegrante)).WithMany().HasForeignKey("integrante_id").OnDelete(DeleteBehavior.Cascade));
    }
}

public class IndisponibilidadeConfiguration : EntityConfiguration<Indisponibilidade>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Indisponibilidade> b)
    {
        b.ToTable("indisponibilidades");
        b.Property(x => x.Motivo).HasMaxLength(300);
        b.HasIndex(x => new { x.MembroId, x.Inicio, x.Fim });
        b.HasOne<Membro>().WithMany().HasForeignKey(x => x.MembroId);
    }
}

public class EscalaConfiguration : EntityConfiguration<Escala>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Escala> b)
    {
        b.ToTable("escalas");
        b.Property(x => x.Titulo).HasMaxLength(150);
        b.Property(x => x.Observacoes).HasMaxLength(1000);
        b.HasIndex(x => new { x.IgrejaId, x.Inicio });
        b.HasIndex(x => new { x.MinisterioId, x.CultoId });
        b.HasOne(x => x.Ministerio).WithMany().HasForeignKey(x => x.MinisterioId);
        b.HasOne(x => x.Culto).WithMany().HasForeignKey(x => x.CultoId);
        b.HasMany(x => x.Itens).WithOne(i => i.Escala).HasForeignKey(i => i.EscalaId).OnDelete(DeleteBehavior.Cascade);
        b.Ignore(x => x.Data);
        b.Ignore(x => x.Publicada);
    }
}

public class EscalaItemConfiguration : EntityConfiguration<EscalaItem>
{
    protected override void ConfigureEntity(EntityTypeBuilder<EscalaItem> b)
    {
        b.ToTable("escalas_itens");
        b.Property(x => x.Token).HasMaxLength(64).IsRequired();
        b.Property(x => x.MotivoRecusa).HasMaxLength(300);
        b.HasIndex(x => x.Token).IsUnique();
        b.HasIndex(x => new { x.MembroId, x.EscalaId });
        b.HasOne(x => x.Membro).WithMany().HasForeignKey(x => x.MembroId);
        b.HasOne(x => x.FuncaoMinisterio).WithMany().HasForeignKey(x => x.FuncaoMinisterioId);
    }
}
