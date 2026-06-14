using Microsoft.EntityFrameworkCore;
using OrderService.API.Data;
using OrderService.API.Services;
using OrderService.API.Services.Grpc;
// using OrderService.API.Services;




var builder = WebApplication.CreateBuilder(args);



// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<
    IOrderService,
    OrderService.API.Services.OrderService>();
    builder.Services.AddScoped<
    IProductGrpcClient, ProductGrpcClient>();
    builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();
builder.Services.AddControllers();
builder.Services.AddDistributedMemoryCache();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

