using OnlineStore.Payment.Domain.Types;
using OnlineStore.Payment.Domain.Operations;
using OnlineStore.Payment.Infrastructure;

namespace OnlineStore.Payment.Domain.Workflows;

public class ExecutePaymentWorkflow
{
    private readonly IPaymentConfigRepository _configRepo;
    private readonly IPaymentRepository _paymentRepo;
    private readonly ExecutePaymentOperation _operation;

    public ExecutePaymentWorkflow(
        IPaymentConfigRepository configRepo,
        IPaymentRepository paymentRepo,
        ExecutePaymentOperation operation)
    {
        _configRepo = configRepo;
        _paymentRepo = paymentRepo;
        _operation = operation;
    }

    public async Task<PaymentEvent> ExecuteAsync(UnvalidatedPayment payment)
    {
        // OP1: Normalizare input (operație de workflow)
        var normalized = NormalizePayment(payment);

        // OP2: Citire config din DB – READ la începutul workflow-ului
        var maxAmount = await _configRepo.GetMaxAllowedAmountAsync();

        // OP3: EXAM OPERATION – execută plata
        var result = _operation.Execute(normalized, maxAmount);

        // OP3.1: Transform – evaluarea stării examenului (cerință)
        var examState = _operation.Transform(result);
        // poți loga examState dacă vrei

        // OP4: Persist + Event – scriere în DB la finalul workflow-ului
        return result switch
        {
            PaymentResult.Success s => await HandleSuccess(s.Payment),
            PaymentResult.Failure f => await HandleFailure(f.Payment),
            _ => throw new InvalidOperationException()
        };
    }

    // OP1 – normalizează metoda, rotunjește suma etc.
    private UnvalidatedPayment NormalizePayment(UnvalidatedPayment payment)
    {
        var method = payment.Method?.Trim();
        if (method != null)
            method = method.Substring(0, Math.Min(method.Length, 20));

        var amount = Math.Round(payment.Amount, 2);

        return payment with
        {
            Method = method ?? string.Empty,
            Amount = amount
        };
    }

    private async Task<PaymentEvent> HandleSuccess(ProcessedPayment payment)
    {
        var id = await _paymentRepo.SaveSucceededAsync(payment);
        return new PaymentSucceededEvent(id, payment.OrderId, payment.Amount.Value, payment.Method);
    }

    private async Task<PaymentEvent> HandleFailure(FailedPayment payment)
    {
        var id = await _paymentRepo.SaveFailedAsync(payment);
        return new PaymentFailedEvent(payment.OriginalPayment.OrderId, payment.Errors);
    }
}
