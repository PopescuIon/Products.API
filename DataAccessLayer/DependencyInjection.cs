using DataAccessLayer.Context;
using DataAccessLayer.Repositories;
using DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MySQLConnection")
            ?? throw new InvalidOperationException("Connection string 'MySQLConnection' is not configured.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseMySQL(connectionString));
        services.AddScoped<IProductsRepository, ProductsRepository>();
        return services;
    }

    /// <summary>Applies pending EF Core migrations, creating the database if it does not exist.</summary>
    public static void ApplyDatabaseMigrations(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();
    }
}
