using AutoMapper;
using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Interfaces;

namespace CleanArchitecture.Application.Features.Categories.Queries
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, Result<CategoryWithProductsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCategoryByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<CategoryWithProductsDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = request.IncludeProducts
                ? await _unitOfWork.Categories.GetCategoryWithProductsAsync(request.Id, cancellationToken)
                : await _unitOfWork.Categories.GetByIdAsync(request.Id, cancellationToken);

            if (category == null)
            {
                return Result<CategoryWithProductsDto>.Failure($"Category with ID {request.Id} not found");
            }

            var categoryDto = _mapper.Map<CategoryWithProductsDto>(category);
            return Result<CategoryWithProductsDto>.Success(categoryDto);
        }
    }
}
