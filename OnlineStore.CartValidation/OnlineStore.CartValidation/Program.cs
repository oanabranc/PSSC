using Microsoft.EntityFrameworkCore;
using OnlineStore.CartValidation.Infrastructure;
using OnlineStore.CartValidation.Domain.Operations;
using OnlineStore.CartValidation.Domain.Workflows;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- ADD EF CORE + DEPENDENCY INJECTION ---
builder.Services.AddDbContext<CartDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CartDb")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ValidateCartOperation>();
builder.Services.AddScoped<ValidateCartWorkflow>();

// --- ADD HTTP CLIENT FOR ORDER PROCESSING ---
builder.Services.AddHttpClient("OrderProcessing", client =>
{
    client.BaseAddress = new Uri("http://localhost:5214"); // portul OrderProcessing
});

// --- BUILD APP ---
var app = builder.Build();

// PIPELINE
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Ensure DB + Seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CartDbContext>();
    db.Database.EnsureCreated();

    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new ProductEntity { ProductCode = "P1", Price = 10m },
            new ProductEntity { ProductCode = "P2", Price = 20m },
            new ProductEntity { ProductCode = "P3", Price = 30m }
        );
        db.SaveChanges();
    }
}

app.Run();