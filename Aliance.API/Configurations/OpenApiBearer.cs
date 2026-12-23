using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace Aliance.API.Configurations;

/// <summary>Adiciona o esquema Bearer (JWT) ao documento OpenAPI, para testar pelo Scalar.</summary>
public class OpenApiBearer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info = new OpenApiInfo { Title = "Aliance API", Version = "v1", Description = "ERP para igrejas: membresia, financeiro, cultos, escalas, louvor e EBD." };

        var esquema = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes["Bearer"] = esquema;
        document.SecurityRequirements.Add(new OpenApiSecurityRequirement { [esquema] = [] });
        return Task.CompletedTask;
    }
}
