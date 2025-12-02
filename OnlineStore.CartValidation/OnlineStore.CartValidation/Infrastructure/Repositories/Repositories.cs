using Microsoft.EntityFrameworkCore;
using OnlineStore.Shared;
using OnlineStore.CartValidation.Domain.Types;

namespace OnlineStore.CartValidation.Infrastructure;

public interface IProductRepository
{
    Task<IDictionary<ProductId, Money>> GetAllPricesAsync();
}

public class ProductRepository : IProductRepository
{
    private readonly CartDbContext _db;

    public ProductRepository(CartDbContext db) => _db = db;

    public async Task<IDictionary<ProductId, Money>> GetAllPricesAsync()
    {
        var products = await _db.Products.ToListAsync();
        return products.ToDictionary(
            p => new ProductId(p.ProductCode),
            p => new Money(p.Price));
    }
}

public interface ICartRepository
{
    Task<Guid> SaveValidatedAsync(ValidatedCart cart);
    Task<Guid> SaveInvalidatedAsync(InvalidatedCart cart);
}

public class CartRepository : ICartRepository
{
    private readonly CartDbContext _db;

    public CartRepository(CartDbContext db) => _db = db;

    public async Task<Guid> SaveValidatedAsync(ValidatedCart cart)
    {
        var entity = new CartEntity
        {
            Id = cart.CartId,
            CustomerEmail = cart.Email.Value,
            Total = cart.Total.Value,
            State = "Validated",
            Lines = cart.Lines.Select(l => new CartLineEntity
            {
                ProductCode = l.ProductId.Value,
                Quantity = l.Quantity.Value,
                UnitPrice = l.UnitPrice.Value
            }).ToList()
        };

        _db.Carts.Add(entity);
        await _db.SaveChangesAsync();
        return entity.Id;
    }

    public async Task<Guid> SaveInvalidatedAsync(InvalidatedCart cart)
    {
        var id = Guid.NewGuid();

        var entity = new CartEntity
        {
            Id = id,
            CustomerEmail = cart.OriginalCart.CustomerEmail,
            Total = 0,
            State = "Invalidated"
        };

        _db.Carts.Add(entity);
        await _db.SaveChangesAsync();
        return id;
    }
}

