using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Features.Products.Queries
{
    public record GetProductsQuery : IRequest<Result<PagedResult<ProductDto>>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchTerm { get; init; }
        public int? CategoryId { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }
        public string? SortBy { get; init; }
        public bool SortDescending { get; init; }
        public bool? IsActive { get; init; }
    }
}
