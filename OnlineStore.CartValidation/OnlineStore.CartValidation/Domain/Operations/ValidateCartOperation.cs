using OnlineStore.Shared;
using OnlineStore.CartValidation.Domain.Types;

namespace OnlineStore.CartValidation.Domain.Operations;

public abstract record CartValidationResult
{
    private CartValidationResult() { }

    public sealed record Valid(ValidatedCart Cart) : CartValidationResult;
    public sealed record Invalid(InvalidatedCart Cart) : CartValidationResult;
}

public class ValidateCartOperation
{
    // 1. EXAM OPERATION – validează coșul
    public CartValidationResult Validate(
        UnvalidatedCart cart,
        IDictionary<ProductId, Money> pricesFromDb)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(cart.CustomerEmail) || !cart.CustomerEmail.Contains("@"))
            errors.Add("Email invalid");

        if (cart.Lines == null || !cart.Lines.Any())
            errors.Add("Cos gol");

        var validatedLines = new List<ValidatedCartLine>();
        decimal total = 0m;

        if (cart.Lines != null)
        {
            foreach (var line in cart.Lines)
            {
                if (line.Quantity <= 0)
                {
                    errors.Add($"Cantitate invalida pentru produsul {line.ProductCode}");
                    continue;
                }

                var pid = new ProductId(line.ProductCode);

                if (!pricesFromDb.TryGetValue(pid, out var price))
                {
                    errors.Add($"Produs inexistent: {line.ProductCode}");
                    continue;
                }

                var qty = new Quantity(line.Quantity);

                validatedLines.Add(new ValidatedCartLine(pid, qty, price));

                total += price.Value * qty.Value;
            }
        }

        if (errors.Any())
        {
            return new CartValidationResult.Invalid(new InvalidatedCart(cart, errors));
        }

        var validated = new ValidatedCart(
            Guid.NewGuid(),
            new CustomerEmail(cart.CustomerEmail),
            validatedLines,
            new Money(total));

        return new CartValidationResult.Valid(validated);
    }

    // 2. METODA DE TRANSFORM (din cerință)
    // transformă rezultatul examenului într-o stare agregată
    public CartExamState Transform(CartValidationResult result)
    {
        return result switch
        {
            CartValidationResult.Valid v => new CartExamState(
                Status: "Passed",
                Total: v.Cart.Total.Value,
                Errors: Array.Empty<string>()),

            CartValidationResult.Invalid i => new CartExamState(
                Status: "Failed",
                Total: 0m,
                Errors: i.Cart.Errors),

            _ => throw new InvalidOperationException()
        };
    }
}
