namespace CleanArchitecture.Application.DTOs
{
    public record CustomerBasketDto
    {
        public string Id { get; init; } = string.Empty;
        public IReadOnlyList<BasketItemDto> Items { get; init; } = new List<BasketItemDto>();
        public decimal Total { get; init; }
        public int TotalItems { get; init; }
    }

    public record BasketItemDto
    {
        public int ProductId { get; init; }
        public string ProductName { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int Quantity { get; init; }
        public string? PictureUrl { get; init; }
        public string? Category { get; init; }
        public decimal SubTotal => Price * Quantity;
    }
}
