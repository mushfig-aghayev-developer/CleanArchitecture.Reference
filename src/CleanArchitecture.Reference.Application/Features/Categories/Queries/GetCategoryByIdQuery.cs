using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Features.Categories.Queries
{
    public record GetCategoryByIdQuery(int Id, bool IncludeProducts = false) : IRequest<Result<CategoryWithProductsDto>>;
}
