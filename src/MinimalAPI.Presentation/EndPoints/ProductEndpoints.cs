
using MediatR;
using MinimalAPI.Application.Products.Commands.CreateProduct;
using MinimalAPI.Application.Products.Dtos;
using MinimalAPI.Application.Products.Queries.GetProductById;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MinimalAPI.Presentation.EndPoints
{
    // Clase estatica que agrupa todos los endpoints de products.
    public static class ProductEndpoints
    {
        // Metodo de extension que sirve para enchufar los endpoints de Products directamente en Program.cs
        public static async Task<IEndpointRouteBuilder> MapProductsEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/v1/api/products").WithTags("Products");

            
            group.MapPost("/", async (CreateProductCommand command, ISender sender, CancellationToken ct) =>
            {
                var product = await sender.Send(command, ct);

                return TypedResults.CreatedAtRoute(product, "GetProductById", new { id = product.Id } );
            
            }).WithName("CreateProduct")
            .WithSummary("Crea un Producto");

            
            group.MapGet("/{id:int}", async Task<Results<Ok<ProductDto>, NotFound>>(int id, ISender sender, CancellationToken ct) => 
            {
                var product = await sender.Send(new GetProductByIdQuery(id), ct);

                if(product == null)
                {
                    return TypedResults.NotFound();
                }

                return TypedResults.Ok(product);
            
            })
            .WithName("GetProductById")
            .WithSummary("Obtiene un producto por su Id");

            return app;
        }
    }
}
