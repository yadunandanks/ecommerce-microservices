using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApi.ProductService.API.Data;
using Grpc.Core;
using Microsoft.EntityFrameworkCore.Storage;
using ProductService.API.Protos;

namespace ProductService.API.Services
{
    public class ProductGrpcServiceImpl: ProductGrpcService.ProductGrpcServiceBase
    {
      private readonly ProductDbContext _db;

        public ProductGrpcServiceImpl( ProductDbContext db)
        {
            this._db= db;
        }

        public override async Task<ProductResponse> GetProductById(
    ProductRequest request,
    ServerCallContext context)
{

var product= await _db.Products.FindAsync( request.Id);

if(product == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    $"Product {request.Id} not found"));
        }


   return  new ProductResponse
   {
       Id= product.Id,
       Name= product.Name,
       Stock= product.Stock,
    Price = (double)product.Price
   };
}
        
    };
        


    }
