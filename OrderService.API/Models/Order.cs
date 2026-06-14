using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrderService.API.Models
{
    public class Order
    {

        public int Id{ get; set; }
      public decimal TotalAmount { get; set; }
      public DateTime CreatedAt { get; set; }

      public ICollection<OrderItem> Items  { get; set; }=new List<OrderItem>();
    }
}