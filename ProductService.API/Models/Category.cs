using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerceApi.Models
{
    public class Category
    {
        public int Id { get; set; }
      public string Name { get; set; }="";
      public string ImageUrl    { get; set; }="";
    public bool     IsActive    { get; set; } = true;


    public ICollection<Product> Products { get; set; }  = new List<Product>();
    }
}