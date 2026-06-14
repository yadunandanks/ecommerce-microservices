using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApi.Data;
using ECommerceApi.DTOs.Categories;
using ECommerceApi.Models;
using ECommerceApi.ProductService.API.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static ECommerceApi.Exceptions.AppExceptions;

namespace ECommerceApi.ProductService.API.Services
{
    public class CategoryService :ICategoryService
    {

        private readonly ProductDbContext _db;

        public CategoryService( ProductDbContext  db)
        {
            this._db=db;
        }
public async Task<List<CategoryDto>> GetAllAsync(
    CancellationToken ct = default)
        {       
            return await _db.Categories.AsNoTracking().Select(c=>ToDto(c)).ToListAsync(ct);
        }



        public async Task<CategoryDto> GetByIdAsync (int Id, CancellationToken ct = default)
        {

         var p = await _db.Categories
    .AsNoTracking()
    .FirstOrDefaultAsync(x => x.Id == Id, ct)
    ?? throw new NotFoundException($"Category {Id} not found");
return ToDto(p);

        }


         public async Task<CategoryDto> CreateAsync( CreateCategoryRequest request,CancellationToken ct=default)
        {

            if(await _db.Categories.AnyAsync((x)=>x.Name==request.Name)) throw new ConflictException($" {request.Name} is already exists");

            var category= new Category
            {
              Name=request.Name,
              ImageUrl=request.ImageUrl

            };
            _db.Categories.Add(category);
            await _db.SaveChangesAsync(ct);
            return ToDto(category); 
            
        }
         
       public async   Task<CategoryDto> UpdateAsync(int id,UpdateCategoryRequest update, CancellationToken ct=default)
        {
          var category= await _db.Categories.FirstOrDefaultAsync((x)=>x.Id==id,ct) ?? throw new NotFoundException($" the category {id} is not found");
           category.Name=update.Name;
           category.ImageUrl=update.ImageUrl;


await _db.SaveChangesAsync(ct);
return ToDto(category);
  


        }
         public async   Task DeleteAsync(int id, CancellationToken ct=default)
        {
             var category =await _db.Categories.FirstOrDefaultAsync((x)=>x.Id==id,ct)
            ?? throw new NotFoundException($"cateogry {id} not found");
            category.IsActive=false;
             await _db.SaveChangesAsync(ct);        
            
        }



        
    private static CategoryDto ToDto(Category p) => new()
    {
        Id           = p.Id,
        Name         = p.Name, 
        ImageUrl     = p.ImageUrl
       
    };
    }

}