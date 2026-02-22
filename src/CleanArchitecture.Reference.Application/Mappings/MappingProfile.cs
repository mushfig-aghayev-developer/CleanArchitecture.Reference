using AutoMapper;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Features.Products.Commands.CreateProduct;
using CleanArchitecture.Domain.AggregateModels.BasketModels;
using CleanArchitecture.Domain.AggregateModels.CategoryModels;
using CleanArchitecture.Domain.AggregateModels.ProductModels;

namespace CleanArchitecture.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(d => d.Price, opt => opt.MapFrom(s => s.Price.Amount))
                .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty));

            CreateMap<Product, ProductSummaryDto>()
                .ForMember(d => d.Price, opt => opt.MapFrom(s => s.Price.Amount))
                .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty));

            CreateMap<Category, CategoryDto>()
                .ForMember(d => d.ProductCount, opt => opt.MapFrom(s => s.Products.Count));

            CreateMap<Category, CategoryWithProductsDto>()
                .ForMember(d => d.Products, opt => opt.MapFrom(s => s.Products));

            CreateMap<CustomerBasket, CustomerBasketDto>()
                .ForMember(d => d.Total, opt => opt.MapFrom(s => s.GetTotal()))
                .ForMember(d => d.TotalItems, opt => opt.MapFrom(s => s.GetTotalItems()));

            CreateMap<BasketItem, BasketItemDto>();
        }
    }
}
