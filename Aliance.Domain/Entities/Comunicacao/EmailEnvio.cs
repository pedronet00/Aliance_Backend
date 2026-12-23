using Aliance.Domain.Common;
using Aliance.Domain.Enums;

namespace Aliance.Domain.Entities.Comunicacao;

/// <summary>
/// Registro de cada e-mail disparado (sucesso ou falha). Serve para consulta e para não repetir
/// envios automáticos (ex.: um parabéns por membro por ano). Igreja nula = e-mail do sistema.
/// </summary>
public class EmailEnvio : EntityBase
{
    public Guid? IgrejaId { get; private set; }
    public CategoriaEmail Categoria { get; private set; }
    public string Para { get; private set; } = null!;
    public string Assunto { get; private set; } = null!;

    /// <summary>Entidade que originou o envio (membro, item de escala, contribuição...).</summary>
    public Guid? ReferenciaId { get; private set; }

    public bool Sucesso { get; private set; }
    public string? ProvedorId { get; private set; }
    public string? Erro { get; private set; }
    public DateTime EnviadoEm { get; private set; }

    private EmailEnvio() { }

    public EmailEnvio(Guid? igrejaId, CategoriaEmail categoria, string para, string assunto, Guid? referenciaId, bool sucesso, string? provedorId, string? erro)
    {
        IgrejaId = igrejaId;
        Categoria = categoria;
        Para = para.Length > 200 ? para[..200] : para;
        Assunto = assunto.Length > 300 ? assunto[..300] : assunto;
        ReferenciaId = referenciaId;
        Sucesso = sucesso;
        ProvedorId = provedorId;
        Erro = erro is { Length: > 1000 } ? erro[..1000] : erro;
        EnviadoEm = DateTime.UtcNow;
    }
}
