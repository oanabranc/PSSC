using Microsoft.EntityFrameworkCore;

namespace OnlineStore.CartValidation.Infrastructure;

public class CartEntity
{
    public Guid Id { get; set; }
    public string CustomerEmail { get; set; } = default!;
    public decimal Total { get; set; }
    public string State { get; set; } = default!; // "Validated" / "Invalidated"
    public List<CartLineEntity> Lines { get; set; } = new();
}

public class CartLineEntity
{
    public int Id { get; set; }
    public Guid CartId { get; set; }
    public string ProductCode { get; set; } = default!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public CartEntity Cart { get; set; } = default!;
}

public class ProductEntity
{
    public string ProductCode { get; set; } = default!;
    public decimal Price { get; set; }
}

public class CartDbContext : DbContext
{
    public CartDbContext(DbContextOptions<CartDbContext> options)
        : base(options) { }

    public DbSet<CartEntity> Carts => Set<CartEntity>();
    public DbSet<CartLineEntity> CartLines => Set<CartLineEntity>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CartEntity>()
            .HasMany(c => c.Lines)
            .WithOne(l => l.Cart)
            .HasForeignKey(l => l.CartId);

        modelBuilder.Entity<ProductEntity>()
            .HasKey(p => p.ProductCode);
    }
}
