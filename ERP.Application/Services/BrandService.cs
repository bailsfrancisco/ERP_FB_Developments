using AutoMapper;
using ERP.Application.DTOs.Entities;
using ERP.Application.Exceptions;
using ERP.Application.Interfaces.Repositories;
using ERP.Application.Interfaces.Services;
using ERP.Domain.Entities.Catalog;
using Microsoft.Extensions.Localization;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Application.Services
{
    public class BrandService : GenericService<Brand, BrandDTO>, IBrandService
    {
        public BrandService(IUnitOfWork unitOfWork, IMapper mapper):base(unitOfWork, mapper)
        {

        }
        public override async Task<int> DeleteAsync(int id)
        {
            var products = await _unitOfWork.ProductRepository
                .GetListAsync();
            //Solo para la demo, luego hay que definir los validadores y specificationPatter para evitar esas querys
            bool readyToDelete = !products.ToList().Any(x=> x.BrandId == id);
            if (readyToDelete)
            {
                return await base.DeleteAsync(id);
            }

            throw new ElementNotFoundException("No se puede borrar la marca seleecionada ya que esta en uso");
        }
    }
}
