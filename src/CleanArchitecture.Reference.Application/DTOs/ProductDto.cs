namespace CleanArchitecture.Application.DTOs
{
    public record ProductDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public string? ProductPicture { get; init; }
        public int StockQuantity { get; init; }
        public bool IsActive { get; init; }
        public string? SKU { get; init; }
        public int CategoryId { get; init; }
        public string CategoryName { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
    }

    public record ProductSummaryDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public string? ProductPicture { get; init; }
        public string CategoryName { get; init; } = string.Empty;
        public bool IsActive { get; init; }
    }
}
