using OnlineStore.Shared;

namespace OnlineStore.Payment.Domain.Types;

// ce primim de la App2 (OrderProcessing)
public record UnvalidatedPayment(
    Guid OrderId,
    decimal Amount,
    string Method); // "Card", "Cash" etc.

// plată reușită
public record ProcessedPayment(
    Guid PaymentId,
    Guid OrderId,
    Money Amount,
    string Method,
    DateTime ProcessedAt);

// plată eșuată
public record FailedPayment(
    UnvalidatedPayment OriginalPayment,
    IReadOnlyList<string> Errors);

// evenimente
public abstract record PaymentEvent;

public record PaymentSucceededEvent(
    Guid PaymentId,
    Guid OrderId,
    decimal Amount,
    string Method) : PaymentEvent;

public record PaymentFailedEvent(
    Guid OrderId,
    IReadOnlyList<string> Errors) : PaymentEvent;

// STAREA DE EXAMEN pentru Payment
public record PaymentExamState(
    string Status,                 // "Passed" / "Failed"
    decimal Amount,
    string Method,
    IReadOnlyList<string> Errors);
