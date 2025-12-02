using Microsoft.EntityFrameworkCore;

namespace OnlineStore.OrderProcessing.Infrastructure;

public class OrderEntity
{
    public Guid Id { get; set; }
    public Guid CartId { get; set; }
    public string CustomerEmail { get; set; } = default!;
    public decimal Total { get; set; }
    public DateTime ProcessedAt { get; set; }
    public string State { get; set; } = default!; // "Processed" / "Failed"
}

public class OrderConfigEntity
{
    public int Id { get; set; }
    public decimal MaxAllowedTotal { get; set; }
}

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options)
        : base(options) { }

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderConfigEntity> Config => Set<OrderConfigEntity>();
}
