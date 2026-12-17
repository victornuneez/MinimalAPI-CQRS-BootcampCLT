using Microsoft.AspNetCore.Diagnostics;
using MediatR;

using System.Text.RegularExpressions;
using FluentValidation;
using ValidationException = FluentValidation.ValidationException;

namespace MinimalAPI.Presentation.ExceptionHandling
{
    // Manejador global de errores que intercepta cualquier excepcion no controlada en la API y la transforma en una respuesta HTTP.
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
        {
            if(exception is ValidationException validationException)
            {
                var errors = validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).ToArray()
                    );
                
                await TypedResults.ValidationProblem(errors)
                    .ExecuteAsync(context);

                return true;
            }

            // Identifica que error exacto tiene exception para asignar un codigo de estado a statusCode
            var statusCode = exception switch
            {
                ArgumentException => StatusCodes.Status400BadRequest,
                BadHttpRequestException error => error.StatusCode,
                _ => StatusCodes.Status500InternalServerError
            };

            // Decide si mostrar el mensaje de error al cliente. (Muestra solo los errores de validacion creados por nosotros)
            var detail = exception is ArgumentException
                ? exception.Message
                : null;

            // Construimos y enviamos la respuesta JSON al cliente.
            await TypedResults.Problem(statusCode: statusCode, detail: detail).ExecuteAsync(context);

            return true;
        }
    }
}
