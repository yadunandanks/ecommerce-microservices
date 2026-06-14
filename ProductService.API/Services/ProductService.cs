using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApi.Data;
using ECommerceApi.DTOs.Common;
using ECommerceApi.DTOs.Products;
using ECommerceApi.Models;
using Microsoft.EntityFrameworkCore;
// using static ECommerceApi.Exceptions.AppExceptions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using ECommerceApi.ProductService.API.Data;
using static ECommerceApi.Exceptions.AppExceptions;
using ProductService.API.Extensions;
// using ECommerceApi.Services;



namespace ECommerceApi.ProductService.API.Services



{
    public class ProductService :IProductService
    {

private readonly ProductDbContext _db;
private readonly ILogger <ProductService>  _logger;

private readonly IDistributedCache _cache;
        public ProductService( ProductDbContext db,ILogger<ProductService> logger, IDistributedCache cache)
        {
            
            this._db=db;
            this._logger=logger;
            this._cache=cache;
        }

        public async Task<PagedResponse<ProductDto>>GetPagedResponseAsync(ProductQueryParams p, CancellationToken ct = default)
        {
            var q= _db.Products.Include(x=>x.Category).AsQueryable();
             if (!string.IsNullOrWhiteSpace(p.Search)) 
             q=q.Where((x)=>x.Name.Contains(p.Search)||(x.Description!=null &&  x.Description.Contains(p.Search)));

             if(p.CategoryId.HasValue) q=q.Where((x)=> x.CategoryId==p.CategoryId.Value);
             if(p.MinPrice.HasValue) q=q.Where((x)=> x.Price>=p.MinPrice.Value);
             if(p.MaxPrice.HasValue) q=q.Where((x)=> x.Price<=p.MaxPrice.Value);



             q= p.SortBy switch
             {
                 "price_asc"=> q.OrderBy(x=>x.Price),
                 "price_desc"=>q.OrderByDescending(x=>x.Price),
                 "newest"=>q.OrderByDescending(x=>x.CreatedAt),
                  _            => q.OrderBy(x => x.Name)
                 

             };

             var total =await q.CountAsync(ct);
             var items= await q.Skip((p.Page-1)* p.PageSize).Take(p.PageSize).Select(p=>ToDto(p)).AsNoTracking()
            .ToListAsync(ct);

            // return new PagedResponse<ProductDto>
            // {
            //       { Items = items, Page = p.Page, PageSize = p.PageSize, TotalCount = total };
            // }


              return new PagedResponse<ProductDto>
        { Items = items, 
        Page = p.Page, 
        PageSize = p.PageSize,
         TotalCount = total };        
        }

          public async Task<ProductDto> GetByIdAsync (int Id, CancellationToken ct = default)

        {
            string cacheKey= $"product_{Id}";

            var cachedJson= await _cache.GetStringAsync(cacheKey,ct);



           if(!string.IsNullOrEmpty(cachedJson))
            {
                 
             _logger.LogInformation("redis hit for Product {Id}", Id);
                
                return JsonSerializer.Deserialize<ProductDto>(cachedJson)!;
 
            }

             _logger.LogInformation("CACHE MISS for Product {Id}", Id);

    _logger.LogInformation("Fetching Product {Id} from Database", Id);

      

           var p= await _db.Products.Include((x)=>x.Category).AsNoTracking().FirstOrDefaultAsync((x)=>x.Id==Id,ct) 
              ?? throw new NotFoundException($"Product {Id} not found");
             
             if(!p.IsInStock())
            {
                throw new BadHttpRequestException("Product is out of stock");
            }
              

            var dto= ToDto(p);

             var json= JsonSerializer.Serialize(dto);

             await _cache.SetStringAsync(cacheKey,json, new DistributedCacheEntryOptions {

                AbsoluteExpirationRelativeToNow=TimeSpan.FromMinutes(5)
             }, ct


               );

return dto;

        }
         public async Task<ProductDto> CreateAsync( CreateProductRequest request,CancellationToken ct=default)
        {
            if(await _db.Products.AnyAsync((x)=>x.Name==request.Name)) throw new ConflictException($" {request.Name} is already exists");

            var product= new Product
            {
               Name        = request.Name,
            Description = request.Description,
            Price       = request.Price,
            Stock       = request.Stock,
            ImageUrl    = request.ImageUrl,
            CategoryId  = request.CategoryId,
            CreatedAt   = DateTime.UtcNow


            };
            _db.Products.Add(product);
            await _db.SaveChangesAsync(ct);
            await _db.Entry(product).Reference(p => p.Category).LoadAsync(ct);
        _logger.LogInformation("Product {Id} created: {Name}", product.Id, product.Name);
        return ToDto(product);



        }
        public async Task<ProductDto> UpdateAsync(int id,UpdateProductRequest update, CancellationToken ct=default)
        {
            
var product= await _db.Products.Include(x=>x.Category).FirstOrDefaultAsync((x)=>x.Id==id,ct) ?? throw new NotFoundException($" the product {id} is not found");
            product.Name= update.Name;
 product.Description = update.Description;
        product.Price       = update.Price;
        product.Stock       = update.Stock;
        product.ImageUrl    = update.ImageUrl;
        product.CategoryId  = update.CategoryId;
        product.UpdatedAt   = DateTime.UtcNow;


await _db.SaveChangesAsync(ct);
_cache.Remove($"product_{id}");
return ToDto(product);


        }
        public  async Task DeleteAsync(int id, CancellationToken ct=default)
        {
            var product =await _db.Products.FirstOrDefaultAsync((x)=>x.Id==id,ct)
            ?? throw new NotFoundException($"Product {id} not found");
            product.IsActive=false;
            product.UpdatedAt=DateTime.UtcNow;
            _cache.Remove($"product_{id}");
             await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Product {Id} soft-deleted", id);

        }

        private static ProductDto ToDto(Product p) => new()
    {
        Id           = p.Id,
        Name         = p.Name,
        Description  = p.Description,
        Price        = p.Price,
        Stock        = p.Stock,
        ImageUrl     = p.ImageUrl,
        CategoryName = p.Category?.Name ?? "",
        CategoryId   = p.CategoryId,
        CreatedAt    = p.CreatedAt
    };
    }

    internal class AppDbContext
    {
    }
}