using Aliance.Domain.Common;
using Aliance.Application.Common;
using Aliance.Application.Rotinas;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Aliance.Infrastructure.Jobs;

/// <summary>
/// Dispara as rotinas automáticas a cada 30 minutos, a partir das 8h (Brasília):
/// parabéns de aniversário e lembretes de escala do dia seguinte. As duas são idempotentes
/// (o log de e-mails e a marca de lembrete evitam repetição), então rodar várias vezes é seguro.
/// Desligue com Rotinas:Habilitadas = false.
/// </summary>
public class RotinasDiariasHostedService(IServiceScopeFactory scopeFactory, IConfiguration configuration, ILogger<RotinasDiariasHostedService> logger)
    : BackgroundService
{
    private static readonly TimeSpan Intervalo = TimeSpan.FromMinutes(30);
    private const int HoraInicio = 8;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("Rotinas:Habilitadas", true))
        {
            logger.LogInformation("Rotinas automáticas desabilitadas por configuração.");
            return;
        }

        await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
        using var timer = new PeriodicTimer(Intervalo);

        do
        {
            if (FusoBrasilia.Agora.Hour >= HoraInicio)
                await ExecutarAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ExecutarAsync(CancellationToken ct)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var rotinas = scope.ServiceProvider.GetRequiredService<IRotinasService>();
            await rotinas.EnviarAniversariosAsync(ct);
            await rotinas.EnviarLembretesEscalaAsync(ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Falha ao executar as rotinas automáticas.");
        }
    }
}
