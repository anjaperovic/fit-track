using System.Net;
using System.Text.Json;
using FitTrack.Application.Common.Exceptions;
using FluentValidation;

namespace FitTrack.API.Middleware;


public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            await PisiOdgovorAsync(context, HttpStatusCode.BadRequest, "Neispravan zahtev.",
                ex.Errors.Select(e => e.ErrorMessage));
        }
        catch (BusinessRuleException ex)
        {
            await PisiOdgovorAsync(context, HttpStatusCode.BadRequest, ex.Message, null);
        }
        catch (NotFoundException ex)
        {
            await PisiOdgovorAsync(context, HttpStatusCode.NotFound, ex.Message, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Neočekivana greška.");
            await PisiOdgovorAsync(context, HttpStatusCode.InternalServerError,
                "Došlo je do neočekivane greške na serveru.", null);
        }
    }

    private static async Task PisiOdgovorAsync(
        HttpContext context, HttpStatusCode status, string poruka, IEnumerable<string>? greske)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;

        var telo = JsonSerializer.Serialize(new { poruka, greske });
        await context.Response.WriteAsync(telo);
    }
}
