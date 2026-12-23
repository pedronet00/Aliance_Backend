namespace Aliance.Domain.Constants;

public static class Roles
{
    /// <summary>Equipe do Aliance: acessa todas as igrejas.</summary>
    public const string SuperAdmin = "SuperAdmin";

    /// <summary>Pastor/secretário geral: tudo dentro da igreja.</summary>
    public const string Administrador = "Administrador";

    /// <summary>Secretaria: membresia, cultos, EBD, comunicados.</summary>
    public const string Secretaria = "Secretaria";

    /// <summary>Tesouraria: contribuições e relatórios financeiros.</summary>
    public const string Tesouraria = "Tesouraria";

    /// <summary>Líder de ministério: escalas e repertório dos ministérios que lidera.</summary>
    public const string Lider = "Lider";

    public static readonly string[] Todas = [SuperAdmin, Administrador, Secretaria, Tesouraria, Lider];

    /// <summary>Perfis que um administrador de igreja pode atribuir.</summary>
    public static readonly string[] DaIgreja = [Administrador, Secretaria, Tesouraria, Lider];
}
