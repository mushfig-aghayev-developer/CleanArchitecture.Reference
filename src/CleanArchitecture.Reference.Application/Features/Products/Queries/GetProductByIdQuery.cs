using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Features.Products.Queries
{
    public record GetProductByIdQuery(int Id) : IRequest<Result<ProductDto>>;
}
