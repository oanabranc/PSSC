using OnlineStore.Shared;

namespace OnlineStore.CartValidation.Domain.Types;

// ce vine de la client (unvalidated)
public record UnvalidatedCart(
    string CustomerEmail,
    IReadOnlyList<UnvalidatedCartLine> Lines);

public record UnvalidatedCartLine(
    string ProductCode,
    int Quantity);

// coș validat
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

public record CartValidatedEvent(
    Guid CartId,
    string CustomerEmail,
    decimal Total) : CartValidationEvent;

public record CartInvalidatedEvent(
    Guid CartId,
    IReadOnlyList<string> Errors) : CartValidationEvent;

public record CartExamState(
    string Status,                 // "Passed" / "Failed"
    decimal Total,
    IReadOnlyList<string> Errors);