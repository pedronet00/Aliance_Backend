namespace Aliance.Application.Common;

/// <summary>Recurso inexistente (ou de outra igreja). A API devolve 404.</summary>
public class NaoEncontradoException(string recurso) : Exception($"{recurso} não encontrado(a).");

/// <summary>Usuário autenticado sem permissão para a operação/escopo. A API devolve 403.</summary>
public class AcessoNegadoException(string mensagem = "Você não tem permissão para esta operação.") : Exception(mensagem);

/// <summary>Conflito com o estado atual (duplicidade, choque de horário). A API devolve 409.</summary>
public class ConflitoException(string mensagem) : Exception(mensagem);
