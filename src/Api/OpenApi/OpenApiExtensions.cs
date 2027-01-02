using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;

namespace CinemaBooking.Api.OpenApi;

public static class OpenApiExtensions
{
    public static IServiceCollection AddApiDocs(this IServiceCollection services)
    {
        return services.AddOpenApi(options =>
        {
            // Describes how clients log in: a JWT in the Authorization header
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Info.Title = "CinemaBooking API";
                document.Info.Description = "Log in through /api/auth/login, then paste the token into the Bearer field.";

                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
                {
                    ["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT"
                    }
                };
                return Task.CompletedTask;
            });

            // Marks only the endpoints that have [Authorize]
            options.AddOperationTransformer((operation, context, cancellationToken) =>
            {
                if (context.Description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>().Any())
                {
                    operation.Security ??= [];
                    operation.Security.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
                    });
                }
                return Task.CompletedTask;
            });
        });
    }
}