using AutoMapper;
using ERP.Application.Interfaces.Contexts;
using ERP.Application.Interfaces.Repositories;
using ERP.Infrastructure.DbContexts;
using ERP.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ERP.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddPersistenceContexts(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddScoped<IApplicationDbContext, ApplicationDbContext>();
        }

        public static void AddRepositories(this IServiceCollection services)
        {
            #region Repositories

            services.AddTransient(typeof(IRepositoryAsync<>), typeof(RepositoryAsync<>));            
           
            services.AddTransient<IProductRepository, ProductRepositoryAsync>();
           
            services.AddTransient<IBrandRepository, BrandRepositoryAsync>();
        
            services.AddTransient<IUnitOfWork, UnitOfWork>();

            services.AddTransient<ILogRepository, LogRepository>();

            #endregion Repositories
        }
    }
}