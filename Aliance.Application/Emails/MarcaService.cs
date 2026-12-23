using Aliance.Domain.Entities.Igrejas;
using Aliance.Domain.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace Aliance.Application.Emails;

/// <summary>Identidade visual da igreja para os e-mails (com cache curto: muda raramente).</summary>
public interface IMarcaService
{
    Task<EmailMarca> ObterAsync(Guid? igrejaId, CancellationToken ct);
}

public class MarcaService(IRepository<Igreja> igrejas, IMemoryCache cache) : IMarcaService
{
    public async Task<EmailMarca> ObterAsync(Guid? igrejaId, CancellationToken ct)
    {
        if (igrejaId is null)
            return EmailMarca.Sistema;

        return await cache.GetOrCreateAsync($"marca:{igrejaId}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            var igreja = await igrejas.ObterPorIdAsync(igrejaId.Value, ct);
            return igreja is null
                ? EmailMarca.Sistema
                : new EmailMarca(igreja.NomeExibicao, igreja.LogoUrl, igreja.Email?.Endereco);
        }) ?? EmailMarca.Sistema;
    }
}
