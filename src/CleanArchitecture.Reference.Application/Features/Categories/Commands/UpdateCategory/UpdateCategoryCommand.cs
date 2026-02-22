using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Features.Categories.Commands.UpdateCategory
{
    public record UpdateCategoryCommand : IRequest<Result<CategoryDto>>
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string? ImageUrl { get; init; }
        public bool IsActive { get; init; } = true;
    }
}
