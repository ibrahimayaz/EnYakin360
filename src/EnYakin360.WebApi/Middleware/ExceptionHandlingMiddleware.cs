using System.Net;
using System.Text.Json;
using EnYakin360.Domain.Exceptions;

namespace EnYakin360.WebApi.Middleware;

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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            NotFoundException e => (HttpStatusCode.NotFound, e.Message),
            ForbiddenException => (HttpStatusCode.Forbidden, "Bu işlem için yetkiniz yok."),
            BusinessRuleException e => (HttpStatusCode.UnprocessableEntity, e.Message),
            DomainException e => (HttpStatusCode.BadRequest, e.Message),
            FluentValidation.ValidationException e => (HttpStatusCode.BadRequest,
                string.Join("; ", e.Errors.Select(err => err.ErrorMessage))),
            _ => (HttpStatusCode.InternalServerError, "Bir hata oluştu.")
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception");
        else
            _logger.LogWarning(exception, "Handled exception: {Message}", exception.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            status = (int)statusCode,
            message,
            traceId = context.TraceIdentifier
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
