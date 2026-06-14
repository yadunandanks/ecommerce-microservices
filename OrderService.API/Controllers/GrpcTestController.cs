using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc;
using ProductService.API.Protos;

namespace OrderService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GrpcTestController : ControllerBase
    {
        
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProduct(int id)
        {
             AppContext.SetSwitch(
    "System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport",
    true);

            var channel= GrpcChannel.ForAddress(
                "http://localhost:5011"
            );

            var client= new ProductGrpcService.ProductGrpcServiceClient(channel);

            var product= await client.GetProductByIdAsync (
            
            new ProductRequest
            {
                Id=id
            }

            );

            return Ok(product);
        }


    }
}