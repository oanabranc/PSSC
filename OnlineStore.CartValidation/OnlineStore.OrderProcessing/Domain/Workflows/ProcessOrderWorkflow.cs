using OnlineStore.OrderProcessing.Domain.Types;
using OnlineStore.OrderProcessing.Domain.Operations;
using OnlineStore.OrderProcessing.Infrastructure.Repositories;
using OnlineStore.OrderProcessing.Infrastructure;


using OnlineStore.Shared;



namespace OnlineStore.OrderProcessing.Domain.Workflows;

public class ProcessOrderWorkflow
{
    private readonly IOrderConfigRepository _configRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly ProcessOrderOperation _operation;
    private readonly IHttpClientFactory _httpClientFactory;

    public ProcessOrderWorkflow(
        IOrderConfigRepository configRepo,
        IOrderRepository orderRepo,
        ProcessOrderOperation operation,
        IHttpClientFactory httpClientFactory)
    {
        _configRepo = configRepo;
        _orderRepo = orderRepo;
        _operation = operation;
        _httpClientFactory = httpClientFactory;
    }
    public async Task<OrderProcessingEvent> ExecuteAsync(UnvalidatedOrder order)
    {
        // OP1: normalizare
        var normalizedOrder = NormalizeOrder(order);

        // OP2: citire configurare
        var maxTotal = await _configRepo.GetMaxAllowedTotalAsync();

        // OP3: validation + processing
        var result = _operation.Process(normalizedOrder, new Money(maxTotal));

        // OP4: persist + return event
        return result switch
        {
            OrderProcessingResult.Success s =>
                await HandleSuccess(s.Order, s.Lines),

            OrderProcessingResult.Failure f =>
                await HandleFailure(f.Order),

            _ => throw new InvalidOperationException()
        };
    }

    private UnvalidatedOrder NormalizeOrder(UnvalidatedOrder order)
    {
        return order with
        {
            CustomerEmail = order.CustomerEmail.Trim().ToLower(),
            Total = Math.Round(order.Total, 2)
        };
    }

    private async Task<OrderProcessingEvent> HandleSuccess(
        ProcessedOrder order,
        List<UnvalidatedOrderLine> lines)
    {
        var id = await _orderRepo.SaveProcessedAsync(order, lines);
      

        return new OrderProcessedEvent(
            id,
            order.CartId,
            order.Email.Value,
            order.Total.Value
        );
    }

    private async Task<OrderProcessingEvent> HandleFailure(FailedOrder order)
    {
        var id = await _orderRepo.SaveFailedAsync(order);

        return new OrderFailedEvent(
            order.OriginalOrder.CartId,
            order.Errors
        );
    }
}
