using OnlineStore.Shared;

namespace OnlineStore.CartValidation.Domain.Types;

// ce vine de la client (unvalidated)
public record UnvalidatedCart(
    string CustomerEmail,
    IReadOnlyList<UnvalidatedCartLine> Lines);

public record UnvalidatedCartLine(
    string ProductCode,
    int Quantity);

// coș validat intern
public record ValidatedCart(
    Guid CartId,
    CustomerEmail Email,
    IReadOnlyList<ValidatedCartLine> Lines,
    Money Total);

public record ValidatedCartLine(
    ProductId ProductId,
    Quantity Quantity,
    Money UnitPrice);

// coș invalidat
public record InvalidatedCart(
    UnvalidatedCart OriginalCart,
    IReadOnlyList<string> Errors);

// evenimente (Succeeded / Failed)
public abstract record CartValidationEvent;

// ------------------------
//  EVENT FINAL: VALIDATED
// ------------------------

// o linie din coș în eventul final transmis spre OrderProcessing
public record CartValidatedLine(
    string ProductCode,
    int Quantity,
    decimal UnitPrice);

// evenimentul complet pentru coș validat
public record CartValidatedEvent(
    Guid CartId,
    string CustomerEmail,
    decimal Total,
    IReadOnlyList<CartValidatedLine> Lines
) : CartValidationEvent;

// ------------------------
//   EVENT FINAL: INVALID
// ------------------------
public record CartInvalidatedEvent(
    Guid CartId,
    IReadOnlyList<string> Errors
) : CartValidationEvent;

// EXAM RESULT STRUCT (doar intern)
public record CartExamState(
    string Status,                 // "Passed" / "Failed"
    decimal Total,
    IReadOnlyList<string> Errors);