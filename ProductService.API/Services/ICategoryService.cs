using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApi.DTOs.Categories;

namespace ECommerceApi.ProductService.API.Services
{
    public interface ICategoryService
    {

    Task<List<CategoryDto>> GetAllAsync(
        CancellationToken ct = default);
 Task<CategoryDto> GetByIdAsync (int Id, CancellationToken ct = default);
         Task<CategoryDto> CreateAsync( CreateCategoryRequest request,CancellationToken ct=default);
         Task<CategoryDto> UpdateAsync(int Id,UpdateCategoryRequest update, CancellationToken ct=default);
         Task DeleteAsync(int id, CancellationToken ct=default);
        
        
    }
}