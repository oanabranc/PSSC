using OnlineStore.Payment.Domain.Types;
using OnlineStore.Shared;

namespace OnlineStore.Payment.Domain.Operations;

public abstract record PaymentResult
{
    private PaymentResult() { }

    public sealed record Success(ProcessedPayment Payment) : PaymentResult;
    public sealed record Failure(FailedPayment Payment) : PaymentResult;
}

public class ExecutePaymentOperation
{
    // EXAM OPERATION – decide dacă plata este validă sau nu
    public PaymentResult Execute(
        UnvalidatedPayment payment,
        Money maxAllowedAmount)
    {
        var errors = new List<string>();

        if (payment.Amount <= 0)
            errors.Add("Suma plății trebuie să fie > 0");

        if (payment.Amount > maxAllowedAmount.Value)
            errors.Add($"Suma depășește limita maximă de {maxAllowedAmount.Value}");

        var allowedMethods = new[] { "Card", "Cash" };
        if (!allowedMethods.Contains(payment.Method, StringComparer.OrdinalIgnoreCase))
            errors.Add("Metodă de plată invalidă (acceptat: Card sau Cash)");

        if (errors.Any())
        {
            return new PaymentResult.Failure(
                new FailedPayment(payment, errors));
        }

        var processed = new ProcessedPayment(
            Guid.NewGuid(),
            payment.OrderId,
            new Money(payment.Amount),
            payment.Method,
            DateTime.UtcNow);

        return new PaymentResult.Success(processed);
    }

    // METODA DE TRANSFORM – cerința cu "transform"
    public PaymentExamState Transform(PaymentResult result)
    {
        return result switch
        {
            PaymentResult.Success s => new PaymentExamState(
                Status: "Passed",
                Amount: s.Payment.Amount.Value,
                Method: s.Payment.Method,
                Errors: Array.Empty<string>()),

            PaymentResult.Failure f => new PaymentExamState(
                Status: "Failed",
                Amount: f.Payment.OriginalPayment.Amount,
                Method: f.Payment.OriginalPayment.Method,
                Errors: f.Payment.Errors),

            _ => throw new InvalidOperationException()
        };
    }
}
