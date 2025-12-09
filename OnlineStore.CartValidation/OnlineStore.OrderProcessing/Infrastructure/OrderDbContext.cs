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

    public List<OrderLineEntity> Lines { get; set; } = new();
}

public class OrderLineEntity
{
    public int Id { get; set; }
    public Guid OrderId { get; set; }
    public string ProductCode { get; set; } = default!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public OrderEntity Order { get; set; } = default!;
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
    public DbSet<OrderLineEntity> OrderLines => Set<OrderLineEntity>();
    public DbSet<OrderConfigEntity> Config => Set<OrderConfigEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderEntity>()
            .HasMany(o => o.Lines)
            .WithOne(l => l.Order)
            .HasForeignKey(l => l.OrderId);
    }
}