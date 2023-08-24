using ERP.Application.DTOs.Entities;
using ERP.Domain.Entities.Catalog;
using System.Threading.Tasks;

namespace ERP.Application.Interfaces.Services
{
    public interface IProductService : IGenericService<Product, ProductDTO>
    {
        Task<int> UpdateImageProduct(int productId, byte[] image);
    }
}
