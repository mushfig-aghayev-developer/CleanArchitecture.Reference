using AutoMapper;
using MediatR;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Interfaces;

namespace CleanArchitecture.Application.Features.Products.Queries
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<PagedResult<ProductDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<PagedResult<ProductDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var (products, totalCount) = await _unitOfWork.Products.GetProductsAsync(request, cancellationToken);

            var productDtos = _mapper.Map<IReadOnlyList<ProductDto>>(products);

            var pagedResult = new PagedResult<ProductDto>(
                productDtos,
                totalCount,
                request.PageNumber,
                request.PageSize
            );

            return Result<PagedResult<ProductDto>>.Success(pagedResult);
        }
    }
}
