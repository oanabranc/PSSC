using Microsoft.EntityFrameworkCore;
using OnlineStore.OrderProcessing.Domain.Types;
using OnlineStore.Shared;

namespace OnlineStore.OrderProcessing.Infrastructure;

public interface IOrderConfigRepository
{
    Task<Money> GetMaxAllowedTotalAsync();
}

public interface IOrderRepository
{
    Task<Guid> SaveProcessedAsync(ProcessedOrder order);
    Task<Guid> SaveFailedAsync(FailedOrder order);
}

public class OrderConfigRepository : IOrderConfigRepository
{
    private readonly OrderDbContext _db;

    public OrderConfigRepository(OrderDbContext db) => _db = db;

    public async Task<Money> GetMaxAllowedTotalAsync()
    {
        var cfg = await _db.Config.FirstAsync();
        return new Money(cfg.MaxAllowedTotal);
    }
}

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _db;

    public OrderRepository(OrderDbContext db) => _db = db;

    public async Task<Guid> SaveProcessedAsync(ProcessedOrder order)
    {
        var entity = new OrderEntity
        {
            Id = order.OrderId,
            CartId = order.CartId,
            CustomerEmail = order.Email.Value,
            Total = order.Total.Value,
            ProcessedAt = order.ProcessedAt,
            State = "Processed"
        };

        _db.Orders.Add(entity);
        await _db.SaveChangesAsync();
        return entity.Id;
    }

    public async Task<Guid> SaveFailedAsync(FailedOrder order)
    {
        var id = Guid.NewGuid();
        var entity = new OrderEntity
        {
            Id = id,
            CartId = order.OriginalOrder.CartId,
            CustomerEmail = order.OriginalOrder.CustomerEmail,
            Total = order.OriginalOrder.Total,
            ProcessedAt = DateTime.UtcNow,
            State = "Failed"
        };

        _db.Orders.Add(entity);
        await _db.SaveChangesAsync();
        return entity.Id;
    }
}
