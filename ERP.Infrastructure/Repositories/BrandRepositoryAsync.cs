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
    public class BrandRepositoryAsync : GenericRepository<Brand>, IBrandRepository
    {
        public BrandRepositoryAsync(ApplicationDbContext context) :base(context)
        {

        }
    }
}
