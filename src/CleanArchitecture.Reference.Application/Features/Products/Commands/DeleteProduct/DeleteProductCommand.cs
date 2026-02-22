using MediatR;
using CleanArchitecture.Application.Common;

namespace CleanArchitecture.Application.Features.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(int Id) : IRequest<Result<bool>>;
}
