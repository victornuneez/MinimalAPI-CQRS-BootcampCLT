using FluentValidation;
using Microsoft.EntityFrameworkCore;
using MinimalAPI.Application.Abstractions;
using MinimalAPI.Application.Behaviors;
using MinimalAPI.Application.Products.Commands.CreateProduct;
using MinimalAPI.Domain.Abstractions;
using MinimalAPI.Infrastructure.Persistence;
using MinimalAPI.Infrastructure.Repositories;
using MinimalAPI.Presentation.EndPoints;
using MinimalAPI.Presentation.ExceptionHandling;
using MinimalAPI.Presentation.Logging;
using Scalar.AspNetCore;
using Serilog;
using MinimalAPI.Application.Products;


var builder = WebApplication.CreateBuilder(args);

// Configura Serilog como proveedor de registros de nuestra aplicacion.
builder.Host.UseSerilog((context, logger) =>
{
    // Lee las configuraciones de Appsettings
    logger.ReadFrom.Configuration(context.Configuration);
    
    // Agreaga una propiedad adicional a cada registro para identificar a nuestra aplicacion.
    logger.Enrich.WithProperty("Application", "ProductsAPI");

    // Establece la consola como destino de los logs.
    logger.WriteTo.Console();

    // Obtiene la direccion de Seq desde nuestra configuracion.
    var seqUrl = context.Configuration["Seq:ServerUrl"];

    if(!string.IsNullOrWhiteSpace(seqUrl))
    {
        // Configura el Sink encargado de enviar los logs al servidor Seq
        logger.WriteTo.Seq(seqUrl);
    }
});

// Obtenemos la cadena de conexion a la base de datos.
// builder.Configuration: accede a las configuraciones de nuesta app.
// GetConnectionString: Busca una cadena de conexion por su nombre.
// ?? Ejecuta la expresion de la derecha si el resultado de la izquierda es null.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException(
    "No se configuro la conexion a PosgreSQL");

// builder.services: Nos permite registrar servicios en el contenedor de dependencias.
// AddDbContext: registra nuestro contexto como Scoped por defecto.
// Options: herramienta que permite configurar el contexto. 
// UseNpgsql: indica que utilizaremos PostgreSQL y proporciona la cadena de conexion.
// El contexto va a recibir estas opciones mediante su constructor.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});


/* Esta linea le dice al contenedor de dependencias "cuando alguna clase solicite IProductRepository, proporcionale una instancia de ProductRepository y
y reutilizala durante la misma peticion HTTP".
 */
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductReadRepository, ProductReadRepository>();

var minimumStock = builder.Configuration
    .GetValue<int>("ProductSettings:MinimumStock", 1);

if (minimumStock < 0)
{
    throw new InvalidOperationException(
        "El stock mínimo configurado no puede ser negativo.");
}

builder.Services.AddSingleton(new ProductSettings(minimumStock));

// Busca y registra los validadores publicos que existen dentro de Application.
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductCommandValidator>(); 

// Esta configuracion le indica a MediatR que busque y registre todos los handlers que contiene la capa Application.
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreateProductCommandHandler>();
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// Registra las herramientas para generar respuestas Http de error con un formato estandarizado.
builder.Services.AddProblemDetails();

// Registra nuestro manejador en el contenedor de dependencias.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Activamos el middleware de registros de Serilog.
app.UseProductsRequestLogging();

// Activa el componente encargado de capturar las excepciones durante el procesamiento de las peticiones y las delega GlobalExceptionHandler.
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapProductsEndpoints();

app.Run();


