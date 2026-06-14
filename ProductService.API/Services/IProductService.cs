using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApi.DTOs.Common;
using ECommerceApi.DTOs.Products;

namespace ECommerceApi.ProductService.API.Services
{
    public interface IProductService
    {

         Task<PagedResponse<ProductDto>> GetPagedResponseAsync (ProductQueryParams p, CancellationToken ct = default);
         Task<ProductDto> GetByIdAsync (int Id, CancellationToken ct = default);
         Task<ProductDto> CreateAsync( CreateProductRequest request,CancellationToken ct=default);
         Task<ProductDto> UpdateAsync(int Id,UpdateProductRequest update, CancellationToken ct=default);
         Task DeleteAsync(int id, CancellationToken ct=default);

         


    }
}