using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
// using Microsoft.Extensions.Caching.Distributed;
using OrderService.API.Data;
using OrderService.API.DTOs;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using static OrderService.API.Execeptions.AppExceptions;
using OrderService.API.Models;
using OrderService.API.Events;
using OrderService.API.Services.Grpc;
// using OrderService.API.DTOs;

namespace OrderService.API.Services
{
    public class OrderService :IOrderService
    {
       private readonly OrderDbContext _db;
      private readonly IDistributedCache _cache;
private readonly ILogger <OrderService>  _logger;
private readonly IMessagePublisher _publisher;

private readonly IProductGrpcClient __productGrpcClient;


public OrderService(OrderDbContext db, IDistributedCache cache, ILogger<OrderService> logger, IMessagePublisher messagePublisher, IProductGrpcClient productGrpcClient)
    {
        _db=db;
        _cache=cache;
        _logger=logger;
        _publisher=messagePublisher;
        __productGrpcClient=productGrpcClient;
    }

     public async Task<OrderDto> GetByIdAsync (int Id)

        {
            string cacheKey= $"order_{Id}";

            var cachedJson= await _cache.GetStringAsync(cacheKey);



           if(!string.IsNullOrEmpty(cachedJson))
            {
                 
             _logger.LogInformation("redis hit for order {Id}", Id);
                
                return JsonSerializer.Deserialize<OrderDto>(cachedJson)!;
 
            }

             _logger.LogInformation("CACHE MISS for Product {Id}", Id);

    _logger.LogInformation("Fetching order {Id} from Database", Id);

      

          var p = await _db.Orders
    .Include(o => o.Items)
    .AsNoTracking()
    .FirstOrDefaultAsync(x => x.Id == Id)
              ?? throw new NotFoundException($"order {Id} not found");

            var dto= ToDto(p);

             var json= JsonSerializer.Serialize(dto);

             await _cache.SetStringAsync(cacheKey,json, new DistributedCacheEntryOptions {

                AbsoluteExpirationRelativeToNow=TimeSpan.FromMinutes(5)
             }


               );

return dto;

        }


         public async Task<OrderDto> CreateAsync(CreateOrderRequest request,CancellationToken ct=default)
        {
            // if(await _db.Orders.AnyAsync((x)=>x.Id==request.ProductId)) throw new ConflictException($" {request.ProductId} is already exists");

            var product = await __productGrpcClient.GetProductByIdAsync(request.ProductId);
            if(product.Stock  < request.Quantity)
            {
                 throw new ConflictException(
        "Insufficient stock");
            }
            
var order = new Order
{
    CreatedAt = DateTime.UtcNow,
    TotalAmount = 0m
};
order.Items.Add(new OrderItem
{
    ProductId = request.ProductId,
    Quantity = request.Quantity,

    // hardcode for now
    UnitPrice = 500
});

 _db.Orders.Add(order);
            await _db.SaveChangesAsync(ct);
_publisher.Publish(
    new OrderCreatedEvent
    {
        OrderId = order.Id,
        ProductId = request.ProductId,
        Quantity = request.Quantity
    });

            await _db.Entry(order).Collection(p => p.Items).LoadAsync(ct);
        _logger.LogInformation("order {Id} created:", order.Id);
        return ToDto(order);



        }


       
private static OrderDto ToDto(Order order)
{
    return new OrderDto
    {
        Id = order.Id,
        TotalAmount = order.TotalAmount,
        CreatedAt = order.CreatedAt,

        Items = order.Items.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId,
            Quantity = i.Quantity,
            Price = i.UnitPrice
        }).ToList()
    };
}

      
    }
}