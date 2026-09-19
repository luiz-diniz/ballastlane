using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using UserLibrary.Application.Exceptions;

namespace UserLibrary.Api.Middleware
{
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
            catch (Exception exception)
            {
                await WriteProblemDetailsAsync(context, exception);
            }
        }

        private async Task WriteProblemDetailsAsync(HttpContext context, Exception exception)
        {
            var (statusCode, title) = Map(exception);

            if (statusCode == StatusCodes.Status500InternalServerError)
                _logger.LogError(exception, "Unhandled exception while processing {Path}", context.Request.Path);
            else
                _logger.LogInformation("Request to {Path} failed with {StatusCode}", context.Request.Path, statusCode);

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode == StatusCodes.Status500InternalServerError ? null : exception.Message,
                Instance = context.Request.Path
            };

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = MediaTypeNames.Application.ProblemJson;

            await context.Response.WriteAsJsonAsync(problemDetails);
        }

        private static (int StatusCode, string Title) Map(Exception exception) => exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            EmailAlreadyInUseException => (StatusCodes.Status409Conflict, "E-mail already in use"),
            InvalidCredentialsException => (StatusCodes.Status401Unauthorized, "Invalid credentials"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };
    }
}
