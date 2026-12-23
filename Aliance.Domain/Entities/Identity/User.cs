using Aliance.Domain.Common;
using Microsoft.AspNetCore.Identity;

namespace Aliance.Domain.Entities.Identity;

/// <summary>
/// Usuário do sistema. Pertence a uma igreja (exceto SuperAdmin) e pode ficar restrito a uma congregação.
/// Pode estar ligado ao cadastro de membro (ex.: líder de ministério), o que habilita as regras de liderança.
/// </summary>
public class User : IdentityUser<Guid>
{
    public string Nome { get; private set; } = null!;
    public Guid? IgrejaId { get; private set; }
    public Guid? CongregacaoId { get; private set; }
    public Guid? MembroId { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? UltimoAcesso { get; private set; }

    private User() { }

    public User(string nome, string email, Guid? igrejaId, Guid? congregacaoId, Guid? membroId)
    {
        Id = Guid.CreateVersion7();
        Email = email.Trim().ToLowerInvariant();
        UserName = Email;
        IgrejaId = igrejaId;
        Ativo = true;
        DataCriacao = DateTime.UtcNow;
        Atualizar(nome, congregacaoId, membroId);
    }

    public void Atualizar(string nome, Guid? congregacaoId, Guid? membroId)
    {
        Nome = Guard.Obrigatorio(nome, "Nome", 150);
        CongregacaoId = Guard.IdOpcional(congregacaoId);
        MembroId = Guard.IdOpcional(membroId);
    }

    public void RegistrarAcesso() => UltimoAcesso = DateTime.UtcNow;
    public void Desativar() => Ativo = false;
    public void Reativar() => Ativo = true;
}
