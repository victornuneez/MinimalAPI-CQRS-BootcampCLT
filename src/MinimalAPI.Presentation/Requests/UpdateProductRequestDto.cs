namespace MinimalAPI.Presentation.Requests
{
    // Usamos un Record Nominal para garantizar una actualizacion completa de los datos y no realizar una actualizacion parcial.
    // Si falta un campo que no sea description ASP.NET Core rechaza la peticion automaticamente con un error 400 Bad Request.
    public record UpdateProductRequestDto
    {
        public required string Name { get; init; }
        public string? Description { get; init; }
        public required decimal Price { get; init; }
        public required int Stock { get; init; }

    }
}
