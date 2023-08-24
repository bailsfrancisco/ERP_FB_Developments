using AutoMapper;
using ERP.Application.DTOs.Entities;
using ERP.Application.Exceptions;
using ERP.Application.Interfaces.Repositories;
using ERP.Application.Interfaces.Services;
using ERP.Domain.Entities.Catalog;
using System.Threading.Tasks;

namespace ERP.Application.Services
{
    public class ProductService : GenericService<Product, ProductDTO>, IProductService
    {
        public ProductService(IUnitOfWork unitOfWork, IMapper mapper):base(unitOfWork, mapper)
        {

        }

        public async Task<int> UpdateImageProduct(int productId, byte[] image)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(productId);
            if (product is null)
            {
                throw new ApiException("EL producto no existe");
            }
            product.Image = image;
            _unitOfWork.ProductRepository.Update(product);
            await _unitOfWork.Commit();
            return productId;
        }
    }
}
