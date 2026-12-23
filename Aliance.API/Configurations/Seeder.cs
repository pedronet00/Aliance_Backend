using Aliance.Domain.Constants;
using Aliance.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace Aliance.API.Configurations;

/// <summary>Cria os perfis e o SuperAdmin inicial (Seed:SuperAdmin), se ainda não existirem.</summary>
public static class Seeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Seeder");

        foreach (var perfil in Roles.Todas)
            if (!await roleManager.RoleExistsAsync(perfil))
                await roleManager.CreateAsync(new IdentityRole<Guid>(perfil) { Id = Guid.CreateVersion7() });

        var email = configuration["Seed:SuperAdmin:Email"];
        var senha = configuration["Seed:SuperAdmin:Senha"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha) || await userManager.FindByEmailAsync(email) is not null)
            return;

        var admin = new User(configuration["Seed:SuperAdmin:Nome"] ?? "Administrador Aliance", email, null, null, null) { EmailConfirmed = true };
        var resultado = await userManager.CreateAsync(admin, senha);

        if (resultado.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, Roles.SuperAdmin);
            logger.LogInformation("SuperAdmin inicial criado: {Email}", email);
        }
        else
        {
            logger.LogError("Falha ao criar o SuperAdmin inicial: {Erros}", string.Join("; ", resultado.Errors.Select(e => e.Description)));
        }
    }
}
