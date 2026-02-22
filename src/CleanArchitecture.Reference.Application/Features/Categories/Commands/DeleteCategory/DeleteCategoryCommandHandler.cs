using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.Interfaces;

namespace CleanArchitecture.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Categories.GetCategoryWithProductsAsync(request.Id, cancellationToken);
            if (category == null)
            {
                return Result<bool>.Failure($"Category with ID {request.Id} not found");
            }

            if (category.Products.Any())
            {
                return Result<bool>.Failure("Cannot delete category with associated products");
            }

            await _unitOfWork.Categories.DeleteAsync(category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
    }
}
