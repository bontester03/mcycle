using System.Text.Json;
using CycleCare.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace CycleCare.Api.Middleware;

/// <summary>Translates exceptions into RFC 7807 ProblemDetails responses.</summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning("Validation failed: {Errors}", ex.Errors);
            await WriteProblem(context, new ValidationProblemDetails(
                ex.Errors.ToDictionary(e => e.Key, e => e.Value))
            {
                Status = ex.StatusCode,
                Title = "Validation failed",
                Type = "https://httpstatuses.com/400"
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Handled application error ({Status}).", ex.StatusCode);
            await WriteProblem(context, new ProblemDetails
            {
                Status = ex.StatusCode,
                Title = ReasonFor(ex.StatusCode),
                Detail = ex.Message,
                Type = $"https://httpstatuses.com/{ex.StatusCode}"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception.");
            await WriteProblem(context, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
                Detail = "Please try again later.",
                Type = "https://httpstatuses.com/500"
            });
        }
    }

    private static string ReasonFor(int status) => status switch
    {
        400 => "Bad request",
        401 => "Unauthorized",
        404 => "Not found",
        409 => "Conflict",
        _ => "Error"
    };

    private static async Task WriteProblem(HttpContext context, ProblemDetails problem)
    {
        if (context.Response.HasStarted) return;
        context.Response.Clear();
        context.Response.StatusCode = problem.Status ?? 500;
        context.Response.ContentType = "application/problem+json";

        var json = JsonSerializer.Serialize(problem, problem.GetType(), new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });
        await context.Response.WriteAsync(json);
    }
}
