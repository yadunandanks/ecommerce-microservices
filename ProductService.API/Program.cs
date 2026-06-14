
// using ECommerceApi.ProductService.API.Data;
// using ECommerceApi.Services;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.ProductService.API.Services;
using ECommerceApi.ProductService.API.Data;
using ProductService.API.Extensions;
using ProductService.API.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core;




var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5011, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2;
    });
});

builder.Services.AddGrpc();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// builder.Services.AddScoped<IProductService, ECommerceApi.ProductService.API.Services.ProductService>();
builder.Services.AddProductServices();
// builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddControllers();
var app = builder.Build();

app.MapGrpcService<ProductGrpcServiceImpl>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();
app.MapControllers();


app.Run();


