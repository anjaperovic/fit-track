using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace FitTrack.API.OpenApi;

/// <summary>
/// Dodaje JWT Bearer šemu u OpenAPI dokument, tako da Scalar prikaže pravo
/// "Authorize" dugme (umesto ručnog dodavanja Authorization header-a na svaki
/// zahtev pojedinačno). Ovo je samo opis šeme za dokumentaciju - stvarna
/// provera tokena i dalje se radi kroz AddAuthentication/AddJwtBearer u
/// FitTrack.Infrastructure/DependencyInjection.cs.
/// </summary>
public class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider) : IOpenApiDocumentTransformer
{
    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        var sheme = (await authenticationSchemeProvider.GetAllSchemesAsync())
            .FirstOrDefault(s => s.Name == "Bearer");

        if (sheme is null)
        {
            return;
        }

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Unesi JWT token dobijen od /auth/login (bez reči 'Bearer', to Scalar dodaje sam)."
        };

        var securityRequirement = new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document, null)] = []
        };

        foreach (var operation in document.Paths?.Values.SelectMany(path => path.Operations.Values) ?? Enumerable.Empty<OpenApiOperation>())
        {
            operation.Security ??= new List<OpenApiSecurityRequirement>();
            operation.Security.Add(securityRequirement);
        }
    }
}
