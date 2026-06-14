using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApi.Models;

namespace ProductService.API.Extensions
{
    public  static class ProductExtensions
    {
        
     public static bool  IsInStock( this Product product  ) {
     
     return product.Stock>0;

     }

    


    }
}