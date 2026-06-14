using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OrderService.API.DTOs;

namespace OrderService.API.Services
{
    public interface IOrderService
    {
       Task<OrderDto> GetByIdAsync(int Id);

       Task<OrderDto> CreateAsync(CreateOrderRequest request,CancellationToken ct=default);
    
    }
}