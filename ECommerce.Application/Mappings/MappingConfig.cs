using AutoMapper;
using ECommerce.Application.DTOs.CategoryDTOs;
using ECommerce.Application.DTOs.PaymentMethodeDtos;
using ECommerce.Application.DTOs.ProductDTOs;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Mappings;

public class MappingConfig : Profile
{
    public MappingConfig()
    {
        CreateMap<Product, GetProductDTO>()
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category));
        CreateMap<ProductDTO, Product>();
        CreateMap<UpdateProductDTO, Product>();

        CreateMap<Category, GetCategoryDTO>()
            .ForMember(dest => dest.getProducts, opt => opt.MapFrom(src => src.Products));
        CreateMap<CategoryDTO, Category>();
        CreateMap<UpdateCategoryDTO, Category>();
        CreateMap<PaymentMethodDto, PaymentMethod>();
    }
}
