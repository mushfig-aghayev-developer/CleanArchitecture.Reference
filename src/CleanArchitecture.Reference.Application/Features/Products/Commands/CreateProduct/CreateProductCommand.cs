using MediatR;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Common;

namespace CleanArchitecture.Application.Features.Products.Commands.CreateProduct
{
    public record CreateProductCommand : IRequest<Result<ProductDto>>
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int CategoryId { get; init; }
        public int StockQuantity { get; init; }
        public string? SKU { get; init; }
        public string? ProductPicture { get; init; }
    }
}
