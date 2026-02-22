using MediatR;
using CleanArchitecture.Application.Common;

namespace CleanArchitecture.Application.Features.Categories.Commands.DeleteCategory
{
    public record DeleteCategoryCommand(int Id) : IRequest<Result<bool>>;
}
