using AutoMapper;
using ERP.Application.DTOs.Entities;
using ERP.Domain.Entities.Catalog;

namespace ERP.Application.Mappings
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDTO>().ReverseMap();
        }
    }
}
