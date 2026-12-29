using APILayer;
using APILayer.Endpoints;
using APILayer.Middleware;
using APILayer.Swagger;
using BusinessLogicLayer;
using DataAccessLayer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDataAccessLayer(builder.Configuration);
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

// Authentication and authorization services, required by UseAuthentication()/UseAuthorization() below.
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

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

// Auth must run after CORS and before the endpoints are mapped.
app.UseAuthentication();
app.UseAuthorization();

app.MapProductAPIEndpoints();

app.Run();

public partial class Program;
