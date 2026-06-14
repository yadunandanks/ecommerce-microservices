using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApi.DTOs.Categories;
using ECommerceApi.DTOs.Common;
using ECommerceApi.DTOs.Products;
using ECommerceApi.ProductService.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerceApi.ProductService.API.Controllers;
// using ECommerceApi.DTOs.Common;

namespace ECommerceApi.ProductService.API.Controllers
{
[ApiController]
[Route("api/categories")]
    public class CategoriesController :ControllerBase
    {


private readonly ICategoryService _categoryservice;

        public CategoriesController( ICategoryService categoryService )=>_categoryservice=categoryService;

[HttpGet]
public async Task<ActionResult<List<CategoryDto>>> GetAll(
    CancellationToken ct)
{
    return Ok(await _categoryservice.GetAllAsync(ct));
}



[HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
        {
            return Ok(await _categoryservice.GetByIdAsync(id,ct));

        }

  [HttpPost] 
  [Authorize(Roles = "Admin")]
  public async Task<ActionResult<CategoryDto>> Create( [FromBody] CreateCategoryRequest createCategoryRequest, CancellationToken ct) 
        {
            
           var category= await _categoryservice.CreateAsync(createCategoryRequest,ct);

           return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);

        }

         [HttpPut("{id:int}")]
        [Authorize]
        public async Task<ActionResult<CategoryDto>> Update( int id, [FromBody] UpdateCategoryRequest updateCategoryRequest,CancellationToken ct )
        {
            
            var category= await _categoryservice.UpdateAsync(id,updateCategoryRequest,ct);
            
            return Ok(category);

        }

          [HttpDelete("{id:int}")]
         [Authorize(Roles = "Admin")]
         public async Task<ActionResult<CategoryDto>> Delete(int id,CancellationToken ct)
        {
             await _categoryservice.DeleteAsync(id,ct); 
             return NoContent();


        }


        
    }
}