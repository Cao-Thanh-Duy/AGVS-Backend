using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AGVS.API.OpenApi;

/// <summary>Khai báo scheme "Bearer" trong tài liệu OpenAPI để Scalar có ô nhập token và client sinh type đúng.</summary>
internal sealed class BearerSecurityTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken ct)
    {
        document.Info.Title = "AGVS API";
        document.Info.Description = "Backend AGVS — dùng chung cho Web Portal, Launcher và Unity. Lỗi: { code, message, details[] }.";
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Access token từ POST /api/v1/auth/login",
        };
        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = [],
        });
        return Task.CompletedTask;
    }
}
