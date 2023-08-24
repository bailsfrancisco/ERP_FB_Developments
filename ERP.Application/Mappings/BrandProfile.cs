using AutoMapper;
using ERP.Application.DTOs.Entities;
using ERP.Domain.Entities.Catalog;

namespace ERP.Application.Mappings
{
    public class BrandProfile : Profile
    {
        public BrandProfile()
        {
            CreateMap<Brand, BrandDTO>().ReverseMap();
        }
    }
}
