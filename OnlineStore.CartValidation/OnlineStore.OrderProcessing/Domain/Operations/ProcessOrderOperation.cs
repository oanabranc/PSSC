using OnlineStore.OrderProcessing.Domain.Types;
using OnlineStore.Shared;

namespace OnlineStore.OrderProcessing.Domain.Operations;

public abstract record OrderProcessingResult
{
    private OrderProcessingResult() { }

    public sealed record Success(ProcessedOrder Order) : OrderProcessingResult;
    public sealed record Failure(FailedOrder Order) : OrderProcessingResult;
}

public class ProcessOrderOperation
{
    // EXAM OPERATION – decide dacă Order e valid sau nu
    public OrderProcessingResult Process(
        UnvalidatedOrder order,
        Money maxAllowedTotal)
    {
        var errors = new List<string>();

        if (order.Total <= 0)
            errors.Add("Totalul comenzii trebuie să fie > 0");

        if (order.Total > maxAllowedTotal.Value)
            errors.Add($"Totalul depășește limita maximă de {maxAllowedTotal.Value}");

        if (string.IsNullOrWhiteSpace(order.CustomerEmail) || !order.CustomerEmail.Contains("@"))
            errors.Add("Email invalid");

        if (errors.Any())
        {
            return new OrderProcessingResult.Failure(
                new FailedOrder(order, errors));
        }

        var processed = new ProcessedOrder(
            Guid.NewGuid(),
            order.CartId,
            new CustomerEmail(order.CustomerEmail),
            new Money(order.Total),
            DateTime.UtcNow);

        return new OrderProcessingResult.Success(processed);
    }

    // METODA DE TRANSFORM – cerința de la exam
    public OrderExamState Transform(OrderProcessingResult result)
    {
        return result switch
        {
            OrderProcessingResult.Success s => new OrderExamState(
                Status: "Passed",
                Total: s.Order.Total.Value,
                Errors: Array.Empty<string>()),

            OrderProcessingResult.Failure f => new OrderExamState(
                Status: "Failed",
                Total: 0m,
                Errors: f.Order.Errors),

            _ => throw new InvalidOperationException()
        };
    }
}
