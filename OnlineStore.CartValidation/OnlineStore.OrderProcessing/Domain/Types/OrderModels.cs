using OnlineStore.Shared;

namespace OnlineStore.OrderProcessing.Domain.Types;

// DTO primit de la aplicația 1 (CartValidation)
public record UnvalidatedOrder(
    Guid CartId,
    string CustomerEmail,
    decimal Total,
    List<UnvalidatedOrderLine> Lines
);

// o linie din comandă
public record UnvalidatedOrderLine(
    string ProductCode,
    int Quantity,
    decimal UnitPrice
);

// dacă ordinul este procesat cu succes
public record ProcessedOrder(
    Guid OrderId,
    Guid CartId,
    CustomerEmail Email,
    Money Total,
    DateTime ProcessedAt);

// dacă procesarea a eșuat
public record FailedOrder(
    UnvalidatedOrder OriginalOrder,
    IReadOnlyList<string> Errors);

// evenimente
public abstract record OrderProcessingEvent;

public record OrderProcessedEvent(
    Guid OrderId,
    Guid CartId,
    string CustomerEmail,
    decimal Total) : OrderProcessingEvent;

public record OrderFailedEvent(
    Guid CartId,
    IReadOnlyList<string> Errors) : OrderProcessingEvent;

// Starea de examen (cerința proiectului)
public record OrderExamState(
    string Status,                 // "Passed" / "Failed"
    decimal Total,
    IReadOnlyList<string> Errors);