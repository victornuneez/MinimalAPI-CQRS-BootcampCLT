namespace MinimalAPI.Presentation.Requests
{
    public record PatchProductRequestDto(string? Name, string? Description, decimal? Price, int? Stock);
}
