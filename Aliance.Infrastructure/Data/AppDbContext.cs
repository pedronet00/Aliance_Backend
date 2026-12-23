using Aliance.Application.Common;
using Aliance.Domain.Common;
using Aliance.Domain.Entities.Comunicacao;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Ebd;
using Aliance.Domain.Entities.Financeiro;
using Aliance.Domain.Entities.Identity;
using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Entities.Louvor;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Entities.Ministerios;
using Aliance.Domain.ValueObjects;
using Aliance.Infrastructure.Data.Converters;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Aliance.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUser currentUser)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Igreja> Igrejas => Set<Igreja>();
    public DbSet<Congregacao> Congregacoes => Set<Congregacao>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Membro> Membros => Set<Membro>();
    public DbSet<MembroHistorico> MembrosHistorico => Set<MembroHistorico>();
    public DbSet<CargoEclesiastico> CargosEclesiasticos => Set<CargoEclesiastico>();
    public DbSet<VinculoFamiliar> VinculosFamiliares => Set<VinculoFamiliar>();

    public DbSet<Contribuicao> Contribuicoes => Set<Contribuicao>();

    public DbSet<Local> Locais => Set<Local>();
    public DbSet<TipoCulto> TiposCulto => Set<TipoCulto>();
    public DbSet<ProgramacaoCulto> ProgramacoesCulto => Set<ProgramacaoCulto>();
    public DbSet<Culto> Cultos => Set<Culto>();
    public DbSet<CultoVisitante> CultosVisitantes => Set<CultoVisitante>();

    public DbSet<Ministerio> Ministerios => Set<Ministerio>();
    public DbSet<FuncaoMinisterio> FuncoesMinisterio => Set<FuncaoMinisterio>();
    public DbSet<MinisterioIntegrante> MinisteriosIntegrantes => Set<MinisterioIntegrante>();
    public DbSet<Indisponibilidade> Indisponibilidades => Set<Indisponibilidade>();
    public DbSet<Escala> Escalas => Set<Escala>();
    public DbSet<EscalaItem> EscalasItens => Set<EscalaItem>();

    public DbSet<Musica> Musicas => Set<Musica>();
    public DbSet<CultoMusica> CultosMusicas => Set<CultoMusica>();

    public DbSet<PeriodoEbd> PeriodosEbd => Set<PeriodoEbd>();
    public DbSet<LicaoEbd> LicoesEbd => Set<LicaoEbd>();
    public DbSet<ClasseEbd> ClassesEbd => Set<ClasseEbd>();
    public DbSet<MatriculaEbd> MatriculasEbd => Set<MatriculaEbd>();
    public DbSet<AulaEbd> AulasEbd => Set<AulaEbd>();
    public DbSet<PresencaEbd> PresencasEbd => Set<PresencaEbd>();

    public DbSet<EmailEnvio> EmailsEnviados => Set<EmailEnvio>();

    /// <summary>
    /// Igreja usada no filtro global. Nulo = sem filtro (SuperAdmin sem igreja selecionada,
    /// rotinas em segundo plano e endpoints anônimos, que buscam por token/e-mail).
    /// Usuário comum sem igreja recebe Guid.Empty: não enxerga nada.
    /// </summary>
    internal Guid? IgrejaFiltro
    {
        get
        {
            if (!currentUser.Autenticado)
                return null;

            if (currentUser.EstaNoPerfil(Domain.Constants.Roles.SuperAdmin))
                return currentUser.IgrejaId;

            return currentUser.IgrejaId ?? Guid.Empty;
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        // FK sem cascata por padrão: excluir algo com dependentes falha em vez de apagar histórico.
        // Os agregados que devem apagar filhos configuram OnDelete(Cascade) explicitamente.
        builder.Conventions.Remove<CascadeDeleteConvention>();

        builder.Properties<string>().HaveMaxLength(500);
        builder.Properties<decimal>().HavePrecision(18, 2);

        builder.Properties<Cpf>().HaveConversion<CpfConverter>().HaveMaxLength(14);
        builder.Properties<Cnpj>().HaveConversion<CnpjConverter>().HaveMaxLength(18);
        builder.Properties<Email>().HaveConversion<EmailConverter>().HaveMaxLength(200);
        builder.Properties<Telefone>().HaveConversion<TelefoneConverter>().HaveMaxLength(11);

        // Enums gravados como texto: legível no banco e estável se a ordem do enum mudar.
        var enums = typeof(EntityBase).Assembly.GetTypes().Where(t => t.IsEnum).Append(typeof(DayOfWeek));
        foreach (var tipo in enums)
            builder.Properties(tipo).HaveConversion<string>().HaveMaxLength(40);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        builder.Entity<User>().ToTable("users");
        builder.Entity<IdentityRole<Guid>>().ToTable("roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        builder.Entity<IdentityUserLogin<Guid>>(b =>
        {
            b.ToTable("user_logins");
            b.Property(l => l.LoginProvider).HasMaxLength(128);
            b.Property(l => l.ProviderKey).HasMaxLength(128);
        });
        builder.Entity<IdentityUserToken<Guid>>(b =>
        {
            b.ToTable("user_tokens");
            b.Property(t => t.LoginProvider).HasMaxLength(128);
            b.Property(t => t.Name).HasMaxLength(128);
        });
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims");

        // Todo DateTime é UTC, menos os horários de agenda (de parede, no fuso da igreja).
        var agenda = new HashSet<(Type, string)>
        {
            (typeof(Culto), nameof(Culto.Inicio)), (typeof(Culto), nameof(Culto.Fim)), (typeof(Escala), nameof(Escala.Inicio))
        };
        foreach (var propriedade in builder.Model.GetEntityTypes().SelectMany(e => e.GetProperties()))
            if ((propriedade.ClrType == typeof(DateTime) || propriedade.ClrType == typeof(DateTime?))
                && !agenda.Contains((propriedade.DeclaringType.ClrType, propriedade.Name)))
                propriedade.SetValueConverter(new UtcConverter());

        // Filtro global por igreja em todas as entidades do tenant.
        var aplicar = typeof(AppDbContext).GetMethod(nameof(AplicarFiltroTenant), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        foreach (var tipo in builder.Model.GetEntityTypes().Select(e => e.ClrType).Where(t => typeof(ITenantEntity).IsAssignableFrom(t) && !t.IsAbstract))
            aplicar.MakeGenericMethod(tipo).Invoke(this, [builder]);
    }

    private void AplicarFiltroTenant<T>(ModelBuilder builder) where T : class, ITenantEntity =>
        builder.Entity<T>().HasQueryFilter(e => IgrejaFiltro == null || e.IgrejaId == IgrejaFiltro);

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var agora = DateTime.UtcNow;
        var userId = currentUser.UserId;
        var filtro = IgrejaFiltro;

        foreach (var entry in ChangeTracker.Entries<EntityBase>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.DataCriacao = agora;
                entry.Entity.IdUsuarioCriacao ??= userId;

                // Defesa em profundidade: nunca grava registro em outra igreja que não a da sessão.
                if (filtro is not null && entry.Entity is ITenantEntity tenant && tenant.IgrejaId != filtro)
                    throw new InvalidOperationException($"Tentativa de gravar {entry.Entity.GetType().Name} em outra igreja.");
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.DataAlteracao = agora;
                entry.Entity.IdUsuarioAlteracao = userId;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
