using AutoMapper;
using ERP.Application.Interfaces.Services;
using ERP.Application.Interfaces.ViewManagers;
using ERP.Application.Managers;
using ERP.Application.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ERP.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddApplicationLayer(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            AddMediator(services);
            AddViewManagers(services);
            AddServices(services);
        }

        private static void AddServices(IServiceCollection services)
        {
            services.AddTransient(typeof(IGenericService<,>), typeof(GenericService<,>));
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<IProductService, ProductService>();            
        }

        private static void AddMediator(IServiceCollection services)
        {
            services.AddMediatR(Assembly.GetExecutingAssembly());
            //services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        }

        private static void AddViewManagers(IServiceCollection services)
        {
            services.AddScoped<IBrandViewManager, BrandViewManager>();
            services.AddScoped<IProductViewManager, ProductViewManager>();
        }
    }
}