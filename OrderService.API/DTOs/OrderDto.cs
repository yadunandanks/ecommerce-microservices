using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OrderService.API.Models;

namespace OrderService.API.DTOs
{
    public class OrderDto
    {
         public int Id{ get; set; }
      public decimal TotalAmount { get; set; }
      public DateTime CreatedAt { get; set; }

      public ICollection<OrderItemDto> Items  { get; set; }=new List<OrderItemDto>();

    }
}