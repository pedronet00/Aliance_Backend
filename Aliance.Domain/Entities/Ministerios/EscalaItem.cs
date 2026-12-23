using Aliance.Domain.Common;
using Aliance.Domain.Entities.Membresia;
using Aliance.Domain.Enums;
using System.Security.Cryptography;

namespace Aliance.Domain.Entities.Ministerios;

/// <summary>Uma pessoa escalada numa função. O token permite confirmar/recusar pelo link do e-mail, sem login.</summary>
public class EscalaItem : TenantEntity
{
    public Guid EscalaId { get; private set; }
    public Escala Escala { get; private set; } = null!;
    public Guid MembroId { get; private set; }
    public Membro Membro { get; private set; } = null!;
    public Guid FuncaoMinisterioId { get; private set; }
    public FuncaoMinisterio FuncaoMinisterio { get; private set; } = null!;

    public StatusConfirmacao Confirmacao { get; private set; }
    public DateTime? RespondidoEm { get; private set; }
    public string? MotivoRecusa { get; private set; }

    public string Token { get; private set; } = null!;
    public DateTime? NotificadoEm { get; private set; }
    public DateTime? LembreteEnviadoEm { get; private set; }

    private EscalaItem() { }

    internal EscalaItem(Guid igrejaId, Guid escalaId, Guid membroId, Guid funcaoId) : base(igrejaId)
    {
        EscalaId = escalaId;
        MembroId = membroId;
        FuncaoMinisterioId = funcaoId;
        Confirmacao = StatusConfirmacao.Pendente;
        Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(24)).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    public void Confirmar()
    {
        Confirmacao = StatusConfirmacao.Confirmado;
        RespondidoEm = DateTime.UtcNow;
        MotivoRecusa = null;
    }

    public void Recusar(string? motivo)
    {
        Confirmacao = StatusConfirmacao.Recusado;
        RespondidoEm = DateTime.UtcNow;
        MotivoRecusa = Guard.Opcional(motivo, "Motivo", 300);
    }

    internal void Reabrir()
    {
        Confirmacao = StatusConfirmacao.Pendente;
        RespondidoEm = null;
        MotivoRecusa = null;
        NotificadoEm = null;
        LembreteEnviadoEm = null;
    }

    /// <summary>Só depois de o provedor aceitar o e-mail: nulo significa que a pessoa ainda não foi avisada.</summary>
    public void MarcarNotificado() => NotificadoEm = DateTime.UtcNow;
    public void MarcarLembreteEnviado() => LembreteEnviadoEm = DateTime.UtcNow;
}
