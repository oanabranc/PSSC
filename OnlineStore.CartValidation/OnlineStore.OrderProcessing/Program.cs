using Microsoft.EntityFrameworkCore;
using OnlineStore.OrderProcessing.Infrastructure;
using OnlineStore.OrderProcessing.Domain.Operations;
using OnlineStore.OrderProcessing.Domain.Workflows;
using OnlineStore.OrderProcessing.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderDb")));

// DI
builder.Services.AddScoped<IOrderConfigRepository, OrderConfigRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ProcessOrderOperation>();
builder.Services.AddScoped<ProcessOrderWorkflow>();
builder.Services.AddHttpClient();


builder.Services.AddHttpClient("Payment", client =>
{
    client.BaseAddress = new Uri("http://localhost:5277"); 
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// creare DB + seed config
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    db.Database.EnsureCreated();

    if (!db.Config.Any())
    {
        db.Config.Add(new OrderConfigEntity
        {
            MaxAllowedTotal = 1000m // limita maximă pentru o comandă
        });
        db.SaveChanges();
    }
}

app.Run();
