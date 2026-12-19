using APILayer.Swagger;
using Microsoft.Extensions.DependencyInjection;

namespace APILayer;

public static class DependencyInjection
{
    /// <summary>Registers the API layer's services. Endpoints are mapped with MapProductAPIEndpoints().</summary>
    public static IServiceCollection AddApiLayer(this IServiceCollection services)
    {
        // 404 and validation errors are returned as RFC 9457 ProblemDetails.
        services.AddProblemDetails();
        services.AddSwaggerDocumentation();
        return services;
    }
}
