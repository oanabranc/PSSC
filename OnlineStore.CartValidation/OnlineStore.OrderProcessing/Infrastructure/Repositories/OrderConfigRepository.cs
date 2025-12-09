using Microsoft.EntityFrameworkCore;

namespace OnlineStore.OrderProcessing.Infrastructure.Repositories;

public interface IOrderConfigRepository
{
    Task<decimal> GetMaxAllowedTotalAsync();
}

public class OrderConfigRepository : IOrderConfigRepository
{
    private readonly OrderDbContext _db;

    public OrderConfigRepository(OrderDbContext db)
    {
        _db = db;
    }

    public async Task<decimal> GetMaxAllowedTotalAsync()
    {
        var cfg = await _db.Config.FirstAsync();
        return cfg.MaxAllowedTotal;
    }
}