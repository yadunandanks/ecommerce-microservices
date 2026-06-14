using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using OrderService.API.DTOs;
using OrderService.API.Services;

namespace OrderService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        
        private readonly IOrderService _orderService;

        public OrderController( IOrderService orderService )
        {
            this._orderService=orderService;
        }

        [HttpGet("{id:int}")]
        public async Task< ActionResult<OrderDto>> GetById(int id)
        {            
            return Ok(await _orderService.GetByIdAsync(id));
        }

        [HttpPost] 
  public async Task<ActionResult<ProductDto>> Create( [FromBody] CreateOrderRequest createOrderRequest, CancellationToken ct) 
        {
            
           var product= await _orderService.CreateAsync(createOrderRequest,ct);

           return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);

        }


    }
}