
using AutoMapper;
using StockFlow.Application.Dtos;
using StockFlow.Domain.Entities;

namespace StockFlow.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductReadDto>()
            .ForCtorParam("Id", opt => opt.MapFrom(src => src.Id))
            .ForCtorParam("Sku", opt => opt.MapFrom(src => src.Sku))
            .ForCtorParam("Name", opt => opt.MapFrom(src => src.Name))
            .ForCtorParam("Price", opt => opt.MapFrom(src => src.Price))
            .ForCtorParam("Quantity", opt => opt.MapFrom(src => src.Quantity))
            .ForCtorParam("ReorderLevel", opt => opt.MapFrom(src => src.ReorderLevel))
            .ForCtorParam("IsActive", opt => opt.MapFrom(src => src.IsActive))
            .ForCtorParam("IsLowStock", opt =>
                opt.MapFrom(src => src.Quantity <= src.ReorderLevel));

        CreateMap<Product, ProductDetailsDto>()
            .ForMember(
                d => d.CategoryName,
                o => o.MapFrom(s => s.Category.Name));

        CreateMap<ProductCreateDto, Product>();

        CreateMap<User, UserDto>();
    }
}
