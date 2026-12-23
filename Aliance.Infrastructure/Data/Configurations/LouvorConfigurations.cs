using Aliance.Domain.Entities.Louvor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aliance.Infrastructure.Data.Configurations;

public class MusicaConfiguration : EntityConfiguration<Musica>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Musica> b)
    {
        b.ToTable("musicas");
        b.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
        b.Property(x => x.Artista).HasMaxLength(150);
        b.Property(x => x.TomOriginal).HasMaxLength(4);
        b.Property(x => x.Tags).HasMaxLength(300);
        b.Property(x => x.Letra).HasColumnType("text");
        b.Property(x => x.Cifra).HasColumnType("text");
        b.HasIndex(x => new { x.IgrejaId, x.Titulo });
        b.Ignore(x => x.ListaTags);
    }
}

public class CultoMusicaConfiguration : EntityConfiguration<CultoMusica>
{
    protected override void ConfigureEntity(EntityTypeBuilder<CultoMusica> b)
    {
        b.ToTable("cultos_musicas");
        b.Property(x => x.Tom).HasMaxLength(4);
        b.Property(x => x.Observacao).HasMaxLength(300);
        b.HasIndex(x => new { x.CultoId, x.Ordem });
        b.HasIndex(x => x.MusicaId);
        b.HasOne(x => x.Culto).WithMany().HasForeignKey(x => x.CultoId);
        b.HasOne(x => x.Musica).WithMany().HasForeignKey(x => x.MusicaId);
        b.HasOne(x => x.Ministrante).WithMany().HasForeignKey(x => x.MinistranteId);
    }
}
