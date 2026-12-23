namespace Aliance.Application.Usuarios;

/// <param name="Senha">Opcional: define a senha direto (sem convite por e-mail).</param>
public sealed record ConvidarUsuarioRequest(string Nome, string Email, IReadOnlyList<string> Perfis, Guid? CongregacaoId, Guid? MembroId, string? Senha);

public sealed record AtualizarUsuarioRequest(string Nome, IReadOnlyList<string> Perfis, Guid? CongregacaoId, Guid? MembroId);

/// <param name="ConviteEnviado">Só na criação com convite: se o e-mail foi aceito pelo provedor. Nulo nos demais casos.</param>
public sealed record UsuarioResponse(
    Guid Id,
    string Nome,
    string Email,
    IReadOnlyList<string> Perfis,
    Guid? CongregacaoId,
    string? CongregacaoNome,
    Guid? MembroId,
    string? MembroNome,
    bool Ativo,
    bool SenhaDefinida,
    DateTime? UltimoAcesso,
    DateTime DataCriacao,
    bool? ConviteEnviado = null);

public interface IUsuarioQueries
{
    Task<List<UsuarioResponse>> ListarAsync(Guid igrejaId, string? busca, Guid? somente, CancellationToken ct);
}
