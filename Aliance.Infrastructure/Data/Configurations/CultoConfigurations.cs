using Aliance.Domain.Entities.Cultos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aliance.Infrastructure.Data.Configurations;

public class LocalConfiguration : EntityConfiguration<Local>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Local> b)
    {
        b.ToTable("locais");
        b.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        b.HasIndex(x => new { x.CongregacaoId, x.Nome }).IsUnique();
        b.OwnsEndereco(x => x.Endereco);
        b.HasOne(x => x.Congregacao).WithMany().HasForeignKey(x => x.CongregacaoId);
    }
}

public class TipoCultoConfiguration : EntityConfiguration<TipoCulto>
{
    protected override void ConfigureEntity(EntityTypeBuilder<TipoCulto> b)
    {
        b.ToTable("tipos_culto");
        b.Property(x => x.Nome).HasMaxLength(80).IsRequired();
        b.Property(x => x.Cor).HasMaxLength(7);
        b.HasIndex(x => new { x.IgrejaId, x.Nome }).IsUnique();
    }
}

public class ProgramacaoCultoConfiguration : EntityConfiguration<ProgramacaoCulto>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ProgramacaoCulto> b)
    {
        b.ToTable("programacoes_culto");
        b.Property(x => x.Titulo).HasMaxLength(150);
        b.HasOne(x => x.Congregacao).WithMany().HasForeignKey(x => x.CongregacaoId);
        b.HasOne(x => x.TipoCulto).WithMany().HasForeignKey(x => x.TipoCultoId);
        b.HasOne(x => x.Local).WithMany().HasForeignKey(x => x.LocalId);
    }
}

public class CultoConfiguration : EntityConfiguration<Culto>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Culto> b)
    {
        b.ToTable("cultos");
        b.Property(x => x.Titulo).HasMaxLength(150);
        b.Property(x => x.Tema).HasMaxLength(200);
        b.Property(x => x.TextoBase).HasMaxLength(200);
        b.Property(x => x.PregadorConvidado).HasMaxLength(150);
        b.Property(x => x.Observacoes).HasMaxLength(4000);

        b.HasIndex(x => new { x.IgrejaId, x.Inicio });
        b.HasIndex(x => new { x.LocalId, x.Inicio });
        b.HasIndex(x => new { x.ProgramacaoCultoId, x.Inicio });

        b.HasOne(x => x.Congregacao).WithMany().HasForeignKey(x => x.CongregacaoId);
        b.HasOne(x => x.TipoCulto).WithMany().HasForeignKey(x => x.TipoCultoId);
        b.HasOne(x => x.Local).WithMany().HasForeignKey(x => x.LocalId);
        b.HasOne<ProgramacaoCulto>().WithMany().HasForeignKey(x => x.ProgramacaoCultoId);
        b.HasOne(x => x.Pregador).WithMany().HasForeignKey(x => x.PregadorId);
        b.HasOne(x => x.Dirigente).WithMany().HasForeignKey(x => x.DirigenteId);
        b.HasMany(x => x.Visitantes).WithOne().HasForeignKey(v => v.CultoId).OnDelete(DeleteBehavior.Cascade);

        b.Ignore(x => x.PublicoTotal);
    }
}

public class CultoVisitanteConfiguration : EntityConfiguration<CultoVisitante>
{
    protected override void ConfigureEntity(EntityTypeBuilder<CultoVisitante> b)
    {
        b.ToTable("cultos_visitantes");
        b.Property(x => x.Nome).HasMaxLength(200).IsRequired();
        b.Property(x => x.ComoConheceu).HasMaxLength(200);
        b.HasOne<Domain.Entities.Membresia.Membro>().WithMany().HasForeignKey(x => x.MembroId);
    }
}
