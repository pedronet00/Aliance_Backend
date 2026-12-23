using Aliance.Application.Auth;
using Aliance.Application.Comunicacao;
using Aliance.Application.Cultos;
using Aliance.Application.Dashboard;
using Aliance.Application.Documentos;
using Aliance.Application.Ebd;
using Aliance.Application.Emails;
using Aliance.Application.Financeiro;
using Aliance.Application.Igrejas;
using Aliance.Application.Louvor;
using Aliance.Application.Membresia;
using Aliance.Application.Ministerios;
using Aliance.Application.Rotinas;
using Aliance.Application.Usuarios;
using Aliance.Domain.Entities.Cultos;
using Aliance.Domain.Entities.Ebd;
using Aliance.Domain.Entities.Identity;
using Aliance.Domain.Entities.Ministerios;
using Aliance.Domain.Repositories;
using Aliance.Infrastructure.Data;
using Aliance.Infrastructure.Data.Queries;
using Aliance.Infrastructure.Data.Repositories;
using Aliance.Infrastructure.Documentos;
using Aliance.Infrastructure.Emails;
using Aliance.Infrastructure.Identity;
using Aliance.Infrastructure.Jobs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Aliance.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection não configurada.");

        services.AddDbContext<AppDbContext>(options => options
            .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
            .UseSnakeCaseNamingConvention());

        // Identity ---------------------------------------------------------------
        services.AddIdentityCore<User>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
                options.Tokens.ProviderMap[TokenProviders.Convite] = new TokenProviderDescriptor(typeof(ConviteTokenProvider));
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders()
            .AddErrorDescriber<IdentityErrorsPtBr>();

        services.Configure<DataProtectionTokenProviderOptions>(o => o.TokenLifespan = TimeSpan.FromMinutes(TokenProviders.ValidadeRedefinicaoMinutos));
        services.AddTransient<ConviteTokenProvider>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddSingleton<ITokenService, JwtTokenService>();

        // Repositórios -----------------------------------------------------------
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IRepository<Culto>, CultoRepository>();
        services.AddScoped<IRepository<Ministerio>, MinisterioRepository>();
        services.AddScoped<IRepository<Escala>, EscalaRepository>();
        services.AddScoped<IRepository<PeriodoEbd>, PeriodoEbdRepository>();
        services.AddScoped<IRepository<ClasseEbd>, ClasseEbdRepository>();
        services.AddScoped<IRepository<AulaEbd>, AulaEbdRepository>();
        services.AddScoped<IContribuicaoRepository, ContribuicaoRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Consultas --------------------------------------------------------------
        services.AddScoped<IIgrejaQueries, IgrejaQueries>();
        services.AddScoped<IUsuarioQueries, UsuarioQueries>();
        services.AddScoped<IMembroQueries, MembroQueries>();
        services.AddScoped<IContribuicaoQueries, ContribuicaoQueries>();
        services.AddScoped<ICultoQueries, CultoQueries>();
        services.AddScoped<IMinisterioQueries, MinisterioQueries>();
        services.AddScoped<ILouvorQueries, LouvorQueries>();
        services.AddScoped<IEbdQueries, EbdQueries>();
        services.AddScoped<IComunicacaoQueries, ComunicacaoQueries>();
        services.AddScoped<IDashboardQueries, DashboardQueries>();
        services.AddScoped<IRotinaQueries, RotinaQueries>();

        // Serviços externos ------------------------------------------------------
        services.Configure<ResendOptions>(configuration.GetSection(ResendOptions.SectionName));
        services.AddHttpClient(ResendEmailSender.HttpClientName, (sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<ResendOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", options.ApiKey);
            client.DefaultRequestHeaders.Add("User-Agent", "Aliance");
            client.Timeout = TimeSpan.FromSeconds(20);
        });
        services.AddScoped<IEmailSender, ResendEmailSender>();
        services.AddSingleton<IPdfGenerator, QuestPdfGenerator>();

        services.AddHostedService<RotinasDiariasHostedService>();

        return services;
    }
}
