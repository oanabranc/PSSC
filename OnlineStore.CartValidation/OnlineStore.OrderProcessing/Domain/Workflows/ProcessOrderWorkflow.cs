using OnlineStore.OrderProcessing.Domain.Types;
using OnlineStore.OrderProcessing.Domain.Operations;
using OnlineStore.OrderProcessing.Infrastructure;

namespace OnlineStore.OrderProcessing.Domain.Workflows;

public class ProcessOrderWorkflow
{
    private readonly IOrderConfigRepository _configRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly ProcessOrderOperation _operation;

    public ProcessOrderWorkflow(
        IOrderConfigRepository configRepo,
        IOrderRepository orderRepo,
        ProcessOrderOperation operation)
    {
        _configRepo = configRepo;
        _orderRepo = orderRepo;
        _operation = operation;
    }

    public async Task<OrderProcessingEvent> ExecuteAsync(UnvalidatedOrder order)
    {
        // OP1: Normalizare input (operație de workflow)
        var normalizedOrder = NormalizeOrder(order);

        // OP2: Citire config din DB (READ la începutul workflow-ului)
        var maxTotal = await _configRepo.GetMaxAllowedTotalAsync();

        // OP3: EXAM OPERATION – procesare comandă
        var result = _operation.Process(normalizedOrder, maxTotal);

        // OP3.1: Transform – starea examenului (cerința cu transform)
        var examState = _operation.Transform(result);
        // examState îl poți loga sau afișa la debug, nu e nevoie să-l scrii în DB

        // OP4: Persist + Event – scriere în DB la final
        return result switch
        {
            OrderProcessingResult.Success s => await HandleSuccess(s.Order),
            OrderProcessingResult.Failure f => await HandleFailure(f.Order),
            _ => throw new InvalidOperationException()
        };
    }

    // OP1 – normalizează emailul (și orice altceva vrei tu)
    private UnvalidatedOrder NormalizeOrder(UnvalidatedOrder order)
    {
        var email = order.CustomerEmail?.Trim().ToLowerInvariant() ?? string.Empty;
        var total = Math.Round(order.Total, 2);

        return order with
        {
            CustomerEmail = email,
            Total = total
        };
    }

    private async Task<OrderProcessingEvent> HandleSuccess(ProcessedOrder order)
    {
        var id = await _orderRepo.SaveProcessedAsync(order);
        return new OrderProcessedEvent(id, order.CartId, order.Email.Value, order.Total.Value);
    }

    private async Task<OrderProcessingEvent> HandleFailure(FailedOrder order)
    {
        var id = await _orderRepo.SaveFailedAsync(order);
        return new OrderFailedEvent(order.OriginalOrder.CartId, order.Errors);
    }
}
