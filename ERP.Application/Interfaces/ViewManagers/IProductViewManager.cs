using AspNetCoreHero.Results;
using ERP.Application.DTOs.Entities;
using ERP.Domain.Entities.Catalog;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Application.Interfaces.ViewManagers
{
    public interface IProductViewManager : IViewManager<Product,ProductDTO>
    {
        Task<Result<IReadOnlyList<BrandDTO>>> GetAllBrands();
        Task<Result<int>> UpdateImageProduct(int productId, byte[] image);
    }
}
