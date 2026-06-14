using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Grpc.Net.Client;
using ProductService.API.Protos;

namespace OrderService.API.Services.Grpc
{
    public class ProductGrpcClient: IProductGrpcClient
    {
        public async Task<ProductResponse> GetProductByIdAsync( int id)
        {
            var channel= GrpcChannel.ForAddress("http://localhost:5011");
            var client= new ProductGrpcService.ProductGrpcServiceClient(channel);

            return await client.GetProductByIdAsync( new ProductRequest
            {
                Id=id
                
            });

        }
        
    }
}