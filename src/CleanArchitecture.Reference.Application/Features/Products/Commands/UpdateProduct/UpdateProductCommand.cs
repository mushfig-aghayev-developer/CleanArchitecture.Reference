using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Features.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand : IRequest<Result<ProductDto>>
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int CategoryId { get; init; }
        public int? StockQuantity { get; init; }
        public string? SKU { get; init; }
        public string? ProductPicture { get; init; }
    }
}
