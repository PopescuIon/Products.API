using APILayer;
using APILayer.Endpoints;
using APILayer.Middleware;
using APILayer.Swagger;
using BusinessLogicLayer;
using DataAccessLayer;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MySQLConnection")
    ?? throw new InvalidOperationException("Connection string 'MySQLConnection' is not configured.");

builder.Services.AddDataAccessLayer(connectionString);
builder.Services.AddBusinessLogicLayer();
builder.Services.AddApiLayer();

// CORS: allow the Angular frontend to call this API.
const string AngularCorsPolicy = "AngularFrontend";
builder.Services.AddCors(options =>
    options.AddPolicy(AngularCorsPolicy, policy => policy
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .WithExposedHeaders("Location")));   // lets the frontend read the URL of a newly created product

var app = builder.Build();

// Creates the MySQL database (if missing) and applies pending migrations on startup.
app.Services.ApplyDatabaseMigrations();

// Global exception handling: logs exceptions and returns 400/500 ProblemDetails.
app.UseExceptionHandlingMiddleware();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

app.UseHttpsRedirection();
app.UseCors(AngularCorsPolicy);
app.MapProductAPIEndpoints();

app.Run();

public partial class Program;
