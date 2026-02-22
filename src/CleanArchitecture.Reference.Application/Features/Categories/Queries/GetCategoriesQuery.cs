using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Features.Categories.Queries
{
    public record GetCategoriesQuery : IRequest<Result<IReadOnlyList<CategoryDto>>>
    {
        public bool? ActiveOnly { get; init; }
    }
}
