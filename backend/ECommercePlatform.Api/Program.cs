using ECommercePlatform.Api.Features.Categories;
using ECommercePlatform.Api.Features.Products;
using ECommercePlatform.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Register controllers
builder.Services.AddControllers();

// 2. Configure SQL Server database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// 3. Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. Configure CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 5. Register authorization services
builder.Services.AddAuthorization();

var app = builder.Build();

// 6. Enable Swagger only in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

// 7. Configure middleware
app.UseHttpsRedirection();

app.UseCors("AngularClient");

app.UseAuthorization();

// 8. Map controller endpoints
app.MapControllers();

app.Run();

// Allows the API to be referenced by integration tests
public partial class Program
{
}
