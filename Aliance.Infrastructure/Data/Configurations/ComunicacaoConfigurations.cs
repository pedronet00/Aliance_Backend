using Microsoft.EntityFrameworkCore;
using Aliance.Domain.Entities.Comunicacao;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aliance.Infrastructure.Data.Configurations;

public class EmailEnvioConfiguration : EntityConfiguration<EmailEnvio>
{
    protected override void ConfigureEntity(EntityTypeBuilder<EmailEnvio> b)
    {
        b.ToTable("emails_enviados");
        b.Property(x => x.Para).HasMaxLength(200).IsRequired();
        b.Property(x => x.Assunto).HasMaxLength(300).IsRequired();
        b.Property(x => x.ProvedorId).HasMaxLength(100);
        b.Property(x => x.Erro).HasMaxLength(1000);
        b.HasIndex(x => new { x.IgrejaId, x.EnviadoEm });
        b.HasIndex(x => new { x.Categoria, x.ReferenciaId });
    }
}
