using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace MinimalAPI.Application.Behaviors
{
    // Middleware interno de MediatR que valida automaticamente cualquier command o query antes de que llegue a su handler usando las reglas definidas con FluentValidation.
    // IPipelineBehavior es una interfaz de MediatR que permite crear pasos intermedios entre el sender.send(command) y el Handler.
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        // Declaramos una coleccion de todos los validadores registrados para una peticion especifica.
        private readonly IEnumerable<IValidator<TRequest>> _validators;


        // Inyeccion de dependencias cuando MediatR ejecuta crea un command o query el contenedor de dependencias de .NET busca automaticamente
        // si se creo una clase CreateProductCommandValidator y la inyecta aca.
        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }


        // Este metodo obligatorio de IPipelineBehavior se ejecuta antes de entrar al Handler real.
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        {
            // Lista vacia donde se juntaran los fallos encontrados.
            var errors = new List<ValidationFailure>();

            // Recorre cada validador asociado al command o query.(Si no hay ninguno no entra al bucle)
            foreach (var validator in _validators)
            {
                // Ejecuta todas las reglas contra los datos de request.
                var result = await validator.ValidateAsync(request, ct);
                errors.AddRange(result.Errors); // Agrega los errores que hubo si los hay a la lista de errores.
            }

            // Si la lista tiene al menos un error se interrumpe la ejecucion lanzando todos los fallos acumulados. Asi no se ejecuta next()
            if(errors.Count > 0)
            {
                throw new ValidationException(errors);
            }

            // Indica a MediatR que continue y ejecute el Handler correspondiente.
            return await next();
        }
    }

}
