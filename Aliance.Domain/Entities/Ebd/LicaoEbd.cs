using Aliance.Domain.Common;

namespace Aliance.Domain.Entities.Ebd;

public class LicaoEbd : TenantEntity
{
    public Guid PeriodoEbdId { get; private set; }
    public int Numero { get; private set; }
    public string Titulo { get; private set; } = null!;
    public DateOnly? Data { get; private set; }
    public string? TextoAureo { get; private set; }

    private LicaoEbd() { }

    internal LicaoEbd(Guid igrejaId, Guid periodoId, int numero, string titulo, DateOnly? data, string? textoAureo) : base(igrejaId)
    {
        PeriodoEbdId = periodoId;
        Atualizar(numero, titulo, data, textoAureo);
    }

    internal void Atualizar(int numero, string titulo, DateOnly? data, string? textoAureo)
    {
        if (numero <= 0)
            throw new DomainException("O número da lição deve ser maior que zero.");

        Numero = numero;
        Titulo = Guard.Obrigatorio(titulo, "Título da lição", 200);
        Data = data;
        TextoAureo = Guard.Opcional(textoAureo, "Texto áureo", 300);
    }
}
