using AutoMapper;
using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Interfaces;

namespace CleanArchitecture.Application.Features.Categories.Queries
{
    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, Result<IReadOnlyList<CategoryDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCategoriesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<CategoryDto>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = request.ActiveOnly == true
                ? await _unitOfWork.Categories.GetActiveCategoriesAsync(cancellationToken)
                : await _unitOfWork.Categories.GetAllAsync(cancellationToken);

            var categoryDtos = _mapper.Map<IReadOnlyList<CategoryDto>>(categories);
            return Result<IReadOnlyList<CategoryDto>>.Success(categoryDtos);
        }
    }
}
