using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApi.ProductService.API.Services;

namespace ProductService.API.Extensions
{
    public static class ServiceCollectionExtensions
    {


public static IServiceCollection AddProductServices(  this IServiceCollection services    )
        {
            
           services.AddScoped<IProductService, ECommerceApi.ProductService.API.Services.ProductService>();
           services.AddScoped<ICategoryService,ECommerceApi.ProductService.API.Services.CategoryService>();

           return services;

        }

        
    }
}