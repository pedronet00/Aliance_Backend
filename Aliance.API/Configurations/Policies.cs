using Aliance.Domain.Constants;

namespace Aliance.API.Configurations;

/// <summary>Políticas de acesso por área. Regras finas (congregação, liderança) ficam nos serviços.</summary>
public static class Policies
{
    public const string SuperAdmin = nameof(SuperAdmin);

    /// <summary>Administração da igreja: usuários, congregações, dados da igreja.</summary>
    public const string Administracao = nameof(Administracao);

    /// <summary>Gestão: membresia, cultos, EBD, comunicados (admin + secretaria).</summary>
    public const string Gestao = nameof(Gestao);

    /// <summary>Financeiro: contribuições e relatórios (admin + tesouraria).</summary>
    public const string Financeiro = nameof(Financeiro);

    /// <summary>Ministérios e escalas (gestão + líderes; o serviço restringe o líder aos seus ministérios).</summary>
    public const string Ministerios = nameof(Ministerios);

    /// <summary>Qualquer perfil da igreja (consultas gerais).</summary>
    public const string Igreja = nameof(Igreja);

    public static IServiceCollection AddAliancePolicies(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(SuperAdmin, p => p.RequireRole(Roles.SuperAdmin))
            .AddPolicy(Administracao, p => p.RequireRole(Roles.SuperAdmin, Roles.Administrador))
            .AddPolicy(Gestao, p => p.RequireRole(Roles.SuperAdmin, Roles.Administrador, Roles.Secretaria))
            .AddPolicy(Financeiro, p => p.RequireRole(Roles.SuperAdmin, Roles.Administrador, Roles.Tesouraria))
            .AddPolicy(Ministerios, p => p.RequireRole(Roles.SuperAdmin, Roles.Administrador, Roles.Secretaria, Roles.Lider))
            .AddPolicy(Igreja, p => p.RequireRole(Roles.Todas));

        return services;
    }
}
