using ERP.Application.Interfaces.Repositories;
using ERP.Infrastructure.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IProductRepository _productRepository;
        private readonly ApplicationDbContext _dbContext;
        private Dictionary<string, object> _dict = new();
        private bool disposed;

        public UnitOfWork(ApplicationDbContext dbContext , IBrandRepository brandRepository, IProductRepository productRepository)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));          
            _brandRepository = brandRepository;
            _productRepository = productRepository;
            LoadGeneric();
        }

        public IProductRepository ProductRepository => _productRepository;
        public IBrandRepository BrandRepository => _brandRepository;

        private void LoadGeneric()
        {
            _dict.Add(nameof(ProductRepository), ProductRepository);
            _dict.Add(nameof(BrandRepository), BrandRepository);
        }

        public async Task<int> Commit(CancellationToken cancellationToken)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
     
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                   
                    _dbContext.Dispose();
                }
            }
          
            disposed = true;
        }

        public IGenericRepository<T> GetRepository<T>() where T : class
        {
            Type _type = GetType();
            foreach (var item in _type.GetProperties())
            {
                if (item.PropertyType.GetInterfaces().Any(x => x.FullName == typeof(IGenericRepository<T>).FullName))
                {
                    return (IGenericRepository<T>)_dict[item.Name];
                }
            }
            // todo : tirar excepcion propia
            throw new NotImplementedException();
        }

        public async Task<int> Commit()
        {
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                throw;
            }
        }
    }
}