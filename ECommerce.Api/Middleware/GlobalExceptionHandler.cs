using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Api.Middleware;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Excepción no controlada: {Message}", exception.Message);

        var (statusCode, title, detail) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "Error de validación", "Uno o más campos son inválidos."),
            NotFoundException => (StatusCodes.Status404NotFound, "Recurso no encontrado", exception.Message),
            DomainException => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio violada", exception.Message),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "No autorizado", exception.Message),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Conflicto", exception.Message),
            ArgumentException => (StatusCodes.Status400BadRequest, "Solicitud inválida", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor", "Ocurrió un error inesperado.")
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        if (exception is ValidationException validationException)
            problem.Extensions["errors"] = validationException.Errors;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
