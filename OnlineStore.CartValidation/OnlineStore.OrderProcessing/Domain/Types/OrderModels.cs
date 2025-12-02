using OnlineStore.Shared;

namespace OnlineStore.OrderProcessing.Domain.Types;

// DTO primit de la aplicația 1
public record UnvalidatedOrder(
    Guid CartId,
    string CustomerEmail,
    decimal Total);

// ordine procesată cu succes
public record ProcessedOrder(
    Guid OrderId,
    Guid CartId,
    CustomerEmail Email,
    Money Total,
    DateTime ProcessedAt);

// ordine eșuată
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

// STAREA DE EXAMEN (pentru cerința cu "metoda de transform")
public record OrderExamState(
    string Status,                 // "Passed" / "Failed"
    decimal Total,
    IReadOnlyList<string> Errors);
