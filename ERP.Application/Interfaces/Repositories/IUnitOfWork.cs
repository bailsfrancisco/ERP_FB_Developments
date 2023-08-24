using System;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        public IProductRepository ProductRepository { get; }
        public IBrandRepository BrandRepository { get; }
        IGenericRepository<T> GetRepository<T>() where T : class;
        Task<int> Commit();
       

    }
}