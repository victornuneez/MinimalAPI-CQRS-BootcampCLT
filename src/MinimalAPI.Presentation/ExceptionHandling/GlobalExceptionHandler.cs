using Microsoft.AspNetCore.Diagnostics;
using ValidationException = FluentValidation.ValidationException;

namespace MinimalAPI.Presentation.ExceptionHandling
{
    // Manejador global de errores que intercepta cualquier excepcion no controlada en la API y la transforma en una respuesta HTTP.
    public class GlobalExceptionHandler : IExceptionHandler
    {
        // ILogger interfaz de ASP.NET Core que tiene los metodos para escribir mensajes en consola.
        private readonly ILogger<GlobalExceptionHandler> _logger;


        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
        {
            // Maneja los errores de Fluent Validation.
            if(exception is ValidationException validationException)
            {
                var errors = validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).ToArray()
                    );

                // Anota un aviso cada vez que un usuario envia datos mal escritos, apuntando exactamente cuantos campos fallaron.
                _logger.LogWarning("Solicitud invalida. Propiedades con errores: {PropertyCount}", errors.Count);
                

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

            // Registrar la excepción según su gravedad.
            if (statusCode >= 500)
            {
                _logger.LogError(
                    exception,
                    "Error interno. Código HTTP: {StatusCode}",
                    statusCode
                );
            }
            else
            {
                _logger.LogWarning(
                    "Excepción {ExceptionType}. Código HTTP: {StatusCode}",
                    exception.GetType().Name,
                    statusCode
                );
            }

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
