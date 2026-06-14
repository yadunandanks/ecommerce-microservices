using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerceApi.DTOs.Products
{
    public class UpdateProductRequest
    {

      public string  Name        { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price       { get; set; }
    public int     Stock       { get; set; }
    public string? ImageUrl    { get; set; }
    public int     CategoryId  { get; set; }

    }
}