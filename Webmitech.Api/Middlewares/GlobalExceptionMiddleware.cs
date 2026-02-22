using System.Text.Json;
using Webmitech.Application.Common.Exceptions;

namespace Webmitech.Api.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // İsteği (request) normal seyrine bırak. 
            await _next(context);
        }
        catch (Exception ex)
        {
            // Eğer içerilerde (Application katmanında) bir hata fırlatılırsa, burada yakala!
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // Eğer fırlatılan hata bizim yazdığımız ValidationException ise:
        if (exception is ValidationException validationException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                Message = "Doğrulama hataları oluştu.",
                Errors = validationException.Errors
            }));
        }

        // Bilinmeyen başka bir hata ise (Örn: Veritabanı bağlantısı koptu):
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            Message = "Sunucuda beklenmeyen bir hata oluştu.",
            Detail = exception.Message
        }));
    }
}