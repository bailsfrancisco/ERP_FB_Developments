using AutoMapper;
using ERP.Application.DTOs.Entities;
using ERP.Web.Areas.Catalog.Models;

namespace ERP.Web.Areas.Catalog.Mappings
{
    internal class ProductProfile : Profile
    {
        public ProductProfile()
        {            
            CreateMap<ProductDTO, ProductViewModel>().ReverseMap();
        }
    }
}