using Microsoft.EntityFrameworkCore;
using OnlineStore.OrderProcessing.Domain.Types;

namespace OnlineStore.OrderProcessing.Infrastructure;

public interface IOrderRepository
{
    Task<Guid> SaveProcessedAsync(ProcessedOrder order, List<UnvalidatedOrderLine> lines);
    Task<Guid> SaveFailedAsync(FailedOrder order);
}


public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _db;

    public OrderRepository(OrderDbContext db)
        => _db = db;

    public async Task<Guid> SaveProcessedAsync(ProcessedOrder order, List<UnvalidatedOrderLine> lines)
    {
        var entity = new OrderEntity
        {
            Id = order.OrderId,
            CartId = order.CartId,
            CustomerEmail = order.Email.Value,
            Total = order.Total.Value,
            ProcessedAt = order.ProcessedAt,
            State = "Processed",
            Lines = lines.Select(l => new OrderLineEntity
            {
                ProductCode = l.ProductCode,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice
            }).ToList()
        };

        _db.Orders.Add(entity);
        await _db.SaveChangesAsync();

        return entity.Id;
    }

    public async Task<Guid> SaveFailedAsync(FailedOrder order)
    {
        var entity = new OrderEntity
        {
            Id = Guid.NewGuid(),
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