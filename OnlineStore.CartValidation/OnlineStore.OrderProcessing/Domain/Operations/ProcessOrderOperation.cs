using OnlineStore.OrderProcessing.Domain.Types;
using OnlineStore.Shared;

namespace OnlineStore.OrderProcessing.Domain.Operations;

// Rezultatul operației de procesare
public abstract record OrderProcessingResult
{
    private OrderProcessingResult() { }

    // Success conține și liniile de comandă
    public sealed record Success(ProcessedOrder Order, List<UnvalidatedOrderLine> Lines) 
        : OrderProcessingResult;

    public sealed record Failure(FailedOrder Order) 
        : OrderProcessingResult;
}

public class ProcessOrderOperation
{
    // EXAM OPERATION – decide dacă order-ul e valid
    public OrderProcessingResult Process(
        UnvalidatedOrder order,
        Money maxAllowedTotal)
    {
        var errors = new List<string>();

        // Validare total
        if (order.Total <= 0)
            errors.Add("Totalul comenzii trebuie să fie > 0");

        if (order.Total > maxAllowedTotal.Value)
            errors.Add($"Totalul depășește limita maximă de {maxAllowedTotal.Value}");

        // Validare email
        if (string.IsNullOrWhiteSpace(order.CustomerEmail) || !order.CustomerEmail.Contains("@"))
            errors.Add("Email invalid");

        // Validare linii
        if (order.Lines == null || order.Lines.Count == 0)
        {
            errors.Add("Comanda nu conține linii.");
        }
        else
        {
            foreach (var l in order.Lines)
            {
                if (string.IsNullOrWhiteSpace(l.ProductCode))
                    errors.Add("Cod produs lipsă.");

                if (l.Quantity <= 0)
                    errors.Add($"Cantitatea trebuie să fie > 0 pentru produsul {l.ProductCode}");

                if (l.UnitPrice <= 0)
                    errors.Add($"Prețul unitar trebuie să fie > 0 pentru produsul {l.ProductCode}");
            }
        }

        // Dacă avem erori → returnăm Failure
        if (errors.Any())
            return new OrderProcessingResult.Failure(
                new FailedOrder(order, errors));

        // Construim obiectul procesat
        var processed = new ProcessedOrder(
            OrderId: Guid.NewGuid(),
            CartId: order.CartId,
            Email: new CustomerEmail(order.CustomerEmail),
            Total: new Money(order.Total),
            ProcessedAt: DateTime.UtcNow
        );

        // Returnăm Success + LINES
        return new OrderProcessingResult.Success(processed, order.Lines);
    }

    // METODA DE TRANSFORM (cerința examenului)
    public OrderExamState Transform(OrderProcessingResult result)
    {
        return result switch
        {
            OrderProcessingResult.Success s => new OrderExamState(
                Status: "Passed",
                Total: s.Order.Total.Value,
                Errors: Array.Empty<string>()
            ),

            OrderProcessingResult.Failure f => new OrderExamState(
                Status: "Failed",
                Total: 0m,
                Errors: f.Order.Errors
            ),

            _ => throw new InvalidOperationException()
        };
    }
}
