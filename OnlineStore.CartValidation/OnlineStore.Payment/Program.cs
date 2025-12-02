using Microsoft.EntityFrameworkCore;
using OnlineStore.Payment.Infrastructure;
using OnlineStore.Payment.Domain.Operations;
using OnlineStore.Payment.Domain.Workflows;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PaymentDb")));

// DI
builder.Services.AddScoped<IPaymentConfigRepository, PaymentConfigRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<ExecutePaymentOperation>();
builder.Services.AddScoped<ExecutePaymentWorkflow>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// create DB + seed config
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    db.Database.EnsureCreated();

    if (!db.Config.Any())
    {
        db.Config.Add(new PaymentConfigEntity
        {
            MaxAllowedAmount = 5000m // limita maximă pt o plată
        });
        db.SaveChanges();
    }
}

app.Run();
