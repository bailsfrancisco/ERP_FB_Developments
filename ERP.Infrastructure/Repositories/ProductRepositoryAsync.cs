using ERP.Application.Interfaces.Repositories;
using ERP.Domain.Entities.Catalog;
using ERP.Infrastructure.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Repositories
{
   public class ProductRepositoryAsync : GenericRepository<Product>, IProductRepository
    {
        public ProductRepositoryAsync(ApplicationDbContext context) :base(context)
        {

        }
    }
}
