using Microsoft.EntityFrameworkCore;

namespace OnlineStore.Payment.Infrastructure;

public class PaymentEntity
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = default!;
    public DateTime ProcessedAt { get; set; }
    public string State { get; set; } = default!; // "Succeeded" / "Failed"
}

public class PaymentConfigEntity
{
    public int Id { get; set; }
    public decimal MaxAllowedAmount { get; set; }
}

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options)
        : base(options) { }

    public DbSet<PaymentEntity> Payments => Set<PaymentEntity>();
    public DbSet<PaymentConfigEntity> Config => Set<PaymentConfigEntity>();
}
