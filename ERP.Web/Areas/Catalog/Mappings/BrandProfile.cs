using AutoMapper;
using ERP.Application.DTOs.Entities;
using ERP.Web.Areas.Catalog.Models;

namespace ERP.Web.Areas.Catalog.Mappings
{
    internal class BrandProfile : Profile
    {
        public BrandProfile()
        {
            CreateMap<BrandDTO, BrandViewModel>().ReverseMap();            
        }
    }
}