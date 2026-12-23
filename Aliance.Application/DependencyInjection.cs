using Aliance.Application.Auth;
using Aliance.Application.Comunicacao;
using Aliance.Application.Cultos;
using Aliance.Application.Dashboard;
using Aliance.Application.Ebd;
using Aliance.Application.Emails;
using Aliance.Application.Financeiro;
using Aliance.Application.Igrejas;
using Aliance.Application.Louvor;
using Aliance.Application.Membresia;
using Aliance.Application.Ministerios;
using Aliance.Application.Rotinas;
using Aliance.Application.Usuarios;
using Microsoft.Extensions.DependencyInjection;

namespace Aliance.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMemoryCache();

        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IMarcaService, MarcaService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IIgrejaService, IgrejaService>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IMembroService, MembroService>();
        services.AddScoped<IContribuicaoService, ContribuicaoService>();
        services.AddScoped<ICadastrosCultoService, CadastrosCultoService>();
        services.AddScoped<ICultoService, CultoService>();
        services.AddScoped<IMinisterioService, MinisterioService>();
        services.AddScoped<IEscalaService, EscalaService>();
        services.AddScoped<IEscalaAvisoService, EscalaAvisoService>();
        services.AddScoped<IEscalaPublicaService, EscalaPublicaService>();
        services.AddScoped<ILouvorService, LouvorService>();
        services.AddScoped<IEbdService, EbdService>();
        services.AddScoped<IComunicacaoService, ComunicacaoService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IRotinasService, RotinasService>();

        return services;
    }
}
