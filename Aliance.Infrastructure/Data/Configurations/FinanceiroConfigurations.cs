using Aliance.Domain.Entities.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aliance.Infrastructure.Data.Configurations;

public class ContribuicaoConfiguration : EntityConfiguration<Contribuicao>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Contribuicao> b)
    {
        b.ToTable("contribuicoes");
        b.Property(x => x.NomeContribuinte).HasMaxLength(200);
        b.Property(x => x.MotivoEstorno).HasMaxLength(500);

        b.HasIndex(x => new { x.IgrejaId, x.Numero }).IsUnique();
        b.HasIndex(x => new { x.IgrejaId, x.Data });
        b.HasIndex(x => new { x.MembroId, x.Competencia });

        b.HasOne(x => x.Congregacao).WithMany().HasForeignKey(x => x.CongregacaoId);
        b.HasOne(x => x.Membro).WithMany().HasForeignKey(x => x.MembroId);
        b.HasOne(x => x.Culto).WithMany().HasForeignKey(x => x.CultoId);

        b.Ignore(x => x.Anonima);
    }
}
