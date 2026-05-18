using Microsoft.EntityFrameworkCore;
using MyAPI.Data;
using MyAPI.Models;

//Service Configuration
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ProductsDb"));

var app = builder.Build();

// Enable Swagger UI for all environments
app.UseSwagger();
app.UseSwaggerUI();

// Seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Widget", Description = "Small widget", Price = 9.99M, Stock = 100 },
            new Product { Name = "Gadget", Description = "Useful gadget", Price = 19.99M, Stock = 50 },
            new Product { Name = "Thingamajig", Description = "Curious item", Price = 4.50M, Stock = 200 }
        );
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
