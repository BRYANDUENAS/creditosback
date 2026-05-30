using System.Text.Json;
using FluentValidation;

namespace CrediFlow.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _log;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> log)
    {
        _next = next; _log = log;
    }

    public async Task Invoke(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (ValidationException ex)
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            ctx.Response.ContentType = "application/json";
            var errors = ex.Errors.Select(e => new { campo = e.PropertyName, mensaje = e.ErrorMessage });
            await ctx.Response.WriteAsync(JsonSerializer.Serialize(new { titulo = "Errores de validación", errores = errors }));
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Error no controlado");
            ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsync(JsonSerializer.Serialize(new { titulo = "Error interno del servidor", detalle = ex.Message }));
        }
    }
}
