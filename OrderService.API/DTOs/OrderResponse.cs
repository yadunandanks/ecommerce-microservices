using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrderService.API.DTOs
{
    public class OrderResponse
    {
        public int Id { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }
    }
}