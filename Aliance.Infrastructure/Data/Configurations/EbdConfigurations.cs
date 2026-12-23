using Aliance.Domain.Entities.Ebd;
using Aliance.Domain.Entities.Membresia;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aliance.Infrastructure.Data.Configurations;

public class PeriodoEbdConfiguration : EntityConfiguration<PeriodoEbd>
{
    protected override void ConfigureEntity(EntityTypeBuilder<PeriodoEbd> b)
    {
        b.ToTable("ebd_periodos");
        b.Property(x => x.Titulo).HasMaxLength(120).IsRequired();
        b.Property(x => x.Revista).HasMaxLength(150);
        b.Property(x => x.Tema).HasMaxLength(200);
        b.HasMany(x => x.Licoes).WithOne().HasForeignKey(l => l.PeriodoEbdId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class LicaoEbdConfiguration : EntityConfiguration<LicaoEbd>
{
    protected override void ConfigureEntity(EntityTypeBuilder<LicaoEbd> b)
    {
        b.ToTable("ebd_licoes");
        b.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
        b.Property(x => x.TextoAureo).HasMaxLength(300);
        b.HasIndex(x => new { x.PeriodoEbdId, x.Numero }).IsUnique();
    }
}

public class ClasseEbdConfiguration : EntityConfiguration<ClasseEbd>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ClasseEbd> b)
    {
        b.ToTable("ebd_classes");
        b.Property(x => x.Nome).HasMaxLength(100).IsRequired();
        b.HasIndex(x => new { x.CongregacaoId, x.Nome }).IsUnique();
        b.HasOne(x => x.Congregacao).WithMany().HasForeignKey(x => x.CongregacaoId);
        b.HasOne(x => x.Local).WithMany().HasForeignKey(x => x.LocalId);
        b.HasMany(x => x.Matriculas).WithOne().HasForeignKey(m => m.ClasseEbdId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Professores).WithMany().UsingEntity(
            "ebd_classes_professores",
            l => l.HasOne(typeof(Membro)).WithMany().HasForeignKey("membro_id"),
            r => r.HasOne(typeof(ClasseEbd)).WithMany().HasForeignKey("classe_id").OnDelete(DeleteBehavior.Cascade));
    }
}

public class MatriculaEbdConfiguration : EntityConfiguration<MatriculaEbd>
{
    protected override void ConfigureEntity(EntityTypeBuilder<MatriculaEbd> b)
    {
        b.ToTable("ebd_matriculas");
        b.HasIndex(x => new { x.ClasseEbdId, x.MembroId });
        b.HasOne(x => x.Membro).WithMany().HasForeignKey(x => x.MembroId);
    }
}

public class AulaEbdConfiguration : EntityConfiguration<AulaEbd>
{
    protected override void ConfigureEntity(EntityTypeBuilder<AulaEbd> b)
    {
        b.ToTable("ebd_aulas");
        b.Property(x => x.Observacoes).HasMaxLength(1000);
        b.HasIndex(x => new { x.ClasseEbdId, x.Data }).IsUnique();
        b.HasOne(x => x.ClasseEbd).WithMany().HasForeignKey(x => x.ClasseEbdId);
        b.HasOne(x => x.LicaoEbd).WithMany().HasForeignKey(x => x.LicaoEbdId);
        b.HasOne(x => x.Professor).WithMany().HasForeignKey(x => x.ProfessorId);
        b.HasMany(x => x.Presencas).WithOne().HasForeignKey(p => p.AulaEbdId).OnDelete(DeleteBehavior.Cascade);
        b.Ignore(x => x.Presentes);
        b.Ignore(x => x.Biblias);
        b.Ignore(x => x.Revistas);
    }
}

public class PresencaEbdConfiguration : EntityConfiguration<PresencaEbd>
{
    protected override void ConfigureEntity(EntityTypeBuilder<PresencaEbd> b)
    {
        b.ToTable("ebd_presencas");
        b.HasIndex(x => new { x.AulaEbdId, x.MembroId }).IsUnique();
        b.HasOne(x => x.Membro).WithMany().HasForeignKey(x => x.MembroId);
    }
}
