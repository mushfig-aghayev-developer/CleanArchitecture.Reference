namespace CleanArchitecture.Application.DTOs
{
    public record CategoryDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string? ImageUrl { get; init; }
        public bool IsActive { get; init; }
        public int ProductCount { get; init; }
        public DateTime CreatedAt { get; init; }
    }

    public record CategoryWithProductsDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string? ImageUrl { get; init; }
        public bool IsActive { get; init; }
        public IReadOnlyList<ProductSummaryDto> Products { get; init; } = new List<ProductSummaryDto>();
    }
}
