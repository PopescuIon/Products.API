using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace APILayer.Swagger;

public static class SwaggerExtensions
{
    private const string DocumentName = "v1";

    /// <summary>Generates the OpenAPI document from the API layer's endpoints.</summary>
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services) =>
        services.AddOpenApi(DocumentName, options =>
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "Products API";
                document.Info.Version = DocumentName;
                document.Info.Description = "Products microservice: add, update, retrieve, search and delete products.";
                return Task.CompletedTask;
            }));

    /// <summary>Serves the OpenAPI JSON at /openapi/v1.json and the Swagger UI at /swagger.</summary>
    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        app.MapOpenApi();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint($"/openapi/{DocumentName}.json", "Products API v1");
            options.DocumentTitle = "Products API";
        });
        return app;
    }
}
