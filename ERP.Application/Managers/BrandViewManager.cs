using AspNetCoreHero.Results;
using AutoMapper;
using ERP.Application.DTOs.Entities;
using ERP.Application.Interfaces.Services;
using ERP.Application.Interfaces.ViewManagers;
using ERP.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Managers
{
    public class BrandViewManager : ViewManager<Brand,BrandDTO>, IBrandViewManager
    {
        public BrandViewManager(IBrandService brandService, IMapper mapper) :base(brandService, mapper)
        {

        }
    }
}
