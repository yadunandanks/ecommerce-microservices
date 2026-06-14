using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerceApi.DTOs.Products
{
    public class ProductQueryParams
    {
 
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
     public string? Search     { get; set; }
    public int?    CategoryId { get; set; }
    public decimal? MinPrice  { get; set; }
    public decimal? MaxPrice  { get; set; }
    public string  SortBy     { get; set; } = "name";
          

    }
}