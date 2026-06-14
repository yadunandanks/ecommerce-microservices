using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductService.API.Protos;

namespace OrderService.API.Services.Grpc
{
    public interface IProductGrpcClient
    {
        Task<ProductResponse>GetProductByIdAsync(int id);
    }
}