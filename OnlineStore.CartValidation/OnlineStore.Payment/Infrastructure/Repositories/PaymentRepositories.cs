using Microsoft.EntityFrameworkCore;
using OnlineStore.Payment.Domain.Types;
using OnlineStore.Shared;

namespace OnlineStore.Payment.Infrastructure;

public interface IPaymentConfigRepository
{
    Task<Money> GetMaxAllowedAmountAsync();
}

public interface IPaymentRepository
{
    Task<Guid> SaveSucceededAsync(ProcessedPayment payment);
    Task<Guid> SaveFailedAsync(FailedPayment payment);
}

public class PaymentConfigRepository : IPaymentConfigRepository
{
    private readonly PaymentDbContext _db;

    public PaymentConfigRepository(PaymentDbContext db) => _db = db;

    public async Task<Money> GetMaxAllowedAmountAsync()
    {
        var cfg = await _db.Config.FirstAsync();
        return new Money(cfg.MaxAllowedAmount);
    }
}

public class PaymentRepository : IPaymentRepository
{
    private readonly PaymentDbContext _db;

    public PaymentRepository(PaymentDbContext db) => _db = db;

    public async Task<Guid> SaveSucceededAsync(ProcessedPayment payment)
    {
        var entity = new PaymentEntity
        {
            Id = payment.PaymentId,
            OrderId = payment.OrderId,
            Amount = payment.Amount.Value,
            Method = payment.Method,
            ProcessedAt = payment.ProcessedAt,
            State = "Succeeded"
        };

        _db.Payments.Add(entity);
        await _db.SaveChangesAsync();
        return entity.Id;
    }

    public async Task<Guid> SaveFailedAsync(FailedPayment payment)
    {
        var id = Guid.NewGuid();

        var entity = new PaymentEntity
        {
            Id = id,
            OrderId = payment.OriginalPayment.OrderId,
            Amount = payment.OriginalPayment.Amount,
            Method = payment.OriginalPayment.Method,
            ProcessedAt = DateTime.UtcNow,
            State = "Failed"
        };

        _db.Payments.Add(entity);
        await _db.SaveChangesAsync();
        return entity.Id;
    }
}
