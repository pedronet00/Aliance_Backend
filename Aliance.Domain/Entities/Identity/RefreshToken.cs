using System.Security.Cryptography;
using System.Text;

namespace Aliance.Domain.Entities.Identity;

/// <summary>Refresh token rotativo: guardamos só o hash; cada uso revoga o atual e emite outro.</summary>
public class RefreshToken
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public DateTime CriadoEm { get; private set; }
    public DateTime ExpiraEm { get; private set; }
    public DateTime? RevogadoEm { get; private set; }

    /// <summary>Igreja selecionada pelo SuperAdmin na sessão (mantida ao renovar o token).</summary>
    public Guid? IgrejaSelecionadaId { get; private set; }

    private RefreshToken() { }

    private RefreshToken(Guid userId, string tokenHash, DateTime expiraEm, Guid? igrejaSelecionadaId)
    {
        UserId = userId;
        TokenHash = tokenHash;
        CriadoEm = DateTime.UtcNow;
        ExpiraEm = expiraEm;
        IgrejaSelecionadaId = igrejaSelecionadaId;
    }

    /// <summary>Cria o token e devolve também o valor em claro (só existe neste momento).</summary>
    public static (RefreshToken Token, string Valor) Gerar(Guid userId, TimeSpan validade, Guid? igrejaSelecionadaId = null)
    {
        var valor = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        return (new RefreshToken(userId, Hash(valor), DateTime.UtcNow.Add(validade), igrejaSelecionadaId), valor);
    }

    public static string Hash(string valor) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(valor)));

    public bool Valido => RevogadoEm is null && DateTime.UtcNow < ExpiraEm;

    public void Revogar() => RevogadoEm ??= DateTime.UtcNow;
}
