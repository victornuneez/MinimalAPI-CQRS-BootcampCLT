using Scalar.AspNetCore;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MinimalAPI.Domain.Abstractions;
using MinimalAPI.Infrastructure.Persistence;
using MinimalAPI.Infrastructure.Repositories;
using MinimalAPI.Application.Products.Commands.CreateProduct;


var builder = WebApplication.CreateBuilder(args);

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


// Esta configuracion le indica a MediatR que busque y registre todos los handlers que contiene la capa Application.
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreateProductCommandHandler>();
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapPost("/v1/api/products", async (
    CreateProductCommand command,
    ISender sender,
    CancellationToken ct) =>
{
    var product = await sender.Send(command, ct);

    return TypedResults.Created($"/v1/api/products/{product.Id}", product);
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();


app.Run();


