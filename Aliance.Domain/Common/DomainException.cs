namespace Aliance.Domain.Common;

/// <summary>Violação de regra de negócio. A API devolve 400 com a mensagem.</summary>
public class DomainException(string message) : Exception(message);
