using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApi.DTOs.Products;
using ECommerceApi.ProductService.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace ECommerceApi.ProductService.API.Controllers
{

    [ApiController]
    [Route("api/products")]
    public class ProductsController: ControllerBase

    {
        private readonly IProductService _productService;


        public ProductsController(IProductService productService) 
        {
            this._productService=productService;



        }

[HttpGet]
        public async Task<ActionResult<ProductDto>> GetAll( [FromQuery] ProductQueryParams p  ,CancellationToken ct)
        {           
           return Ok(await _productService.GetPagedResponseAsync(p,ct));

        }

[HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken ct)
        {
            return Ok(await _productService.GetByIdAsync(id,ct));

        }

  [HttpPost] 
  [Authorize(Roles = "Admin")]
  public async Task<ActionResult<ProductDto>> Create( [FromBody] CreateProductRequest createProductRequest, CancellationToken ct) 
        {
            
           var product= await _productService.CreateAsync(createProductRequest,ct);

           return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);

        }

        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<ActionResult<ProductDto>> Update( int id, [FromBody] UpdateProductRequest updateProductRequest,CancellationToken ct )
        {
            
            var product= await _productService.UpdateAsync(id,updateProductRequest,ct);
            
            return Ok(product);

        }

        [HttpDelete("{id:int}")]
         [Authorize(Roles = "Admin")]
         public async Task<ActionResult<ProductDto>> Delete(int id,CancellationToken ct)
        {
             await _productService.DeleteAsync(id,ct); 
             
             return NoContent();


        }





       


    }
}