using System.Diagnostics;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace APILayer.Middleware;

/// <summary>
/// Catches every exception thrown further down the pipeline, logs it (including its inner exception),
/// and returns a ProblemDetails response: 400 for malformed requests (missing body, invalid JSON)
/// and for requests rejected by the business layer's validators (with the errors per field),
/// otherwise a generic 500. In Development the 500 response also carries the exception and inner exception details.
/// </summary>
public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // The client disconnected; there is no one to send a response to.
            logger.LogInformation("Request {Method} {Path} was cancelled by the client.", context.Request.Method, context.Request.Path);
        }
        catch (BadHttpRequestException ex)
        {
            logger.LogWarning(ex, "Bad request {Method} {Path}: {Message}", context.Request.Method, context.Request.Path, ex.Message);
            await WriteProblemAsync(context, ex.StatusCode, "Invalid request.", ex.Message);
        }
        catch (ValidationException ex) when (!context.Response.HasStarted)
        {
            // Thrown by the services when a request breaks a validation rule.
            logger.LogInformation("Validation failed for {Method} {Path}: {Message}", context.Request.Method, context.Request.Path, ex.Message);
            context.Response.Clear();
            await TypedResults.ValidationProblem(new ValidationResult(ex.Errors).ToDictionary()).ExecuteAsync(context);
        }
        catch (Exception ex)
        {
            LogUnhandledException(context, ex);

            // Exception details are shown only in Development; other environments get a generic message.
            Dictionary<string, object?>? details = environment.IsDevelopment()
                ? new()
                {
                    ["exceptionType"] = ex.GetType().FullName,
                    ["exceptionMessage"] = ex.Message,
                    ["innerException"] = ex.InnerException is null
                        ? null
                        : new { type = ex.InnerException.GetType().FullName, message = ex.InnerException.Message },
                }
                : null;

            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.", "The server could not process the request. Please try again later.",
                details);
        }
    }

    private void LogUnhandledException(HttpContext context, Exception ex)
    {
        if (ex.InnerException is null)
        {
            logger.LogError(ex,
                "Unhandled exception for {Method} {Path}: {ExceptionType}: {ExceptionMessage}. Inner exception: none",
                context.Request.Method, context.Request.Path, ex.GetType().FullName, ex.Message);
        }
        else
        {
            logger.LogError(ex,
                "Unhandled exception for {Method} {Path}: {ExceptionType}: {ExceptionMessage}. Inner exception: {InnerExceptionType}: {InnerExceptionMessage}",
                context.Request.Method, context.Request.Path, ex.GetType().FullName, ex.Message,
                ex.InnerException.GetType().FullName, ex.InnerException.Message);
        }
    }

    private async Task WriteProblemAsync(HttpContext context, int statusCode, string title, string detail,
        Dictionary<string, object?>? extensions = null)
    {
        if (context.Response.HasStarted)
        {
            logger.LogWarning("The response has already started; the error response cannot be written.");
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        var problem = new ProblemDetails { Status = statusCode, Title = title, Detail = detail, Instance = context.Request.Path };
        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;
        if (extensions is not null)
        {
            foreach (var (key, value) in extensions)
                problem.Extensions[key] = value;
        }

        await context.Response.WriteAsJsonAsync(problem, (System.Text.Json.JsonSerializerOptions?)null, "application/problem+json");
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    /// <summary>Adds global exception handling. Call it first so it wraps the whole pipeline.</summary>
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder app) =>
        app.UseMiddleware<ExceptionHandlingMiddleware>();
}
