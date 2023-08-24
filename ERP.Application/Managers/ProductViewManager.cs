using AspNetCoreHero.Results;
using AutoMapper;
using ERP.Application.DTOs.Entities;
using ERP.Application.Interfaces.Services;
using ERP.Application.Interfaces.ViewManagers;
using ERP.Domain.Entities.Catalog;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Application.Managers
{
    public class ProductViewManager : ViewManager<Product, ProductDTO>, IProductViewManager
    {
        private readonly IProductService _productservice;
        private readonly IMapper _mapper;
        private readonly IBrandService _brandService;

        public ProductViewManager(IProductService productservice, IMapper mapper, IBrandService brandService) :
            base(productservice, mapper)
        {
            _productservice = productservice;
            _mapper = mapper;
            _brandService = brandService;
        }

        public async Task<Result<IReadOnlyList<BrandDTO>>> GetAllBrands()
        {
            var brands = await  _brandService.GetListAsync();
            var brandsDto = _mapper.Map<IReadOnlyList<BrandDTO>>(brands);
            return Result<IReadOnlyList<BrandDTO>>.Success(brandsDto);
        }

        public async Task<Result<int>> UpdateImageProduct(int productId, byte[] image)
        {
            var idUpdated =  await _productservice.UpdateImageProduct(productId, image);
            return Result<int>.Success(idUpdated);
        }
    }
}
