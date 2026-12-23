namespace Aliance.Application.Configurations;

public class EmailOptions
{
    public const string SectionName = "Email";

    /// <summary>Endereço do front, usado nos links de convite e redefinição de senha.</summary>
    public string FrontendUrl { get; set; } = "http://localhost:5173";

    /// <summary>Endereço público desta API, usado nos links de confirmação de escala (páginas servidas pela própria API).</summary>
    public string ApiPublicUrl { get; set; } = "http://localhost:5101";
}
