using AutoMapper;
using Proyecto.Aplication.Dtos.Producto;
using Proyecto.Entities;

namespace Proyecto.WebApi.Mapping
{
    public class ProductoMappingProfile : Profile
    {
        public ProductoMappingProfile()
        {
            CreateMap<Producto, ProductoResponseDto>();

            CreateMap<ProductoRequestDto, Producto>()
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Category,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Marca,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Stocks,
                    opt => opt.Ignore());
        }
    }
}