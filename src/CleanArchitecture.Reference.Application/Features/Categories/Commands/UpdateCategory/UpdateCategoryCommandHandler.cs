using AutoMapper;
using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Interfaces;

namespace CleanArchitecture.Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Result<CategoryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<CategoryDto>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(request.Id, cancellationToken);
            if (category == null)
            {
                return Result<CategoryDto>.Failure($"Category with ID {request.Id} not found");
            }

            var existingCategory = await _unitOfWork.Categories.GetCategoryByNameAsync(request.Name, cancellationToken);
            if (existingCategory != null && existingCategory.Id != request.Id)
            {
                return Result<CategoryDto>.Failure($"Category with name '{request.Name}' already exists");
            }

            category.SetName(request.Name);
            category.SetDescription(request.Description);
            category.SetImageUrl(request.ImageUrl);
            
            if (request.IsActive)
                category.Activate();
            else
                category.Deactivate();

            await _unitOfWork.Categories.UpdateAsync(category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return Result<CategoryDto>.Success(categoryDto);
        }
    }
}
