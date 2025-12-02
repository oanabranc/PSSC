using OnlineStore.CartValidation.Domain.Types;
using OnlineStore.CartValidation.Domain.Operations;
using OnlineStore.CartValidation.Infrastructure;

namespace OnlineStore.CartValidation.Domain.Workflows;

public class ValidateCartWorkflow
{
    private readonly IProductRepository _productRepo;
    private readonly ICartRepository _cartRepo;
    private readonly ValidateCartOperation _operation;

    public ValidateCartWorkflow(
        IProductRepository productRepo,
        ICartRepository cartRepo,
        ValidateCartOperation operation)
    {
        _productRepo = productRepo;
        _cartRepo = cartRepo;
        _operation = operation;
    }

    public async Task<CartValidationEvent> ExecuteAsync(UnvalidatedCart cart)
    {
        // OP1: Normalizare input (operație simplă în workflow)
        var normalizedCart = NormalizeCart(cart);

        // OP2: Citire prețuri din DB (READ la începutul workflow-ului)
        var prices = await _productRepo.GetAllPricesAsync();

        // OP3: EXAM OPERATION – validare coș
        var validationResult = _operation.Validate(normalizedCart, prices);

        // OP3.1: Transform – evaluarea stării examenului (din cerință)
        var examState = _operation.Transform(validationResult);
        // examState îl poți folosi la log / debug, dar nu e obligatoriu pentru DB

        // OP4: Persist + Event – scriere în DB (la finalul workflow-ului)
        return validationResult switch
        {
            CartValidationResult.Valid v => await HandleValid(v.Cart),
            CartValidationResult.Invalid i => await HandleInvalid(i.Cart),
            _ => throw new InvalidOperationException()
        };
    }

    // OP1 – normalizează emailul și filtrează linii invalide
    private UnvalidatedCart NormalizeCart(UnvalidatedCart cart)
    {
        var email = cart.CustomerEmail?.Trim().ToLowerInvariant() ?? string.Empty;

        var lines = cart.Lines?
            .Where(l => !string.IsNullOrWhiteSpace(l.ProductCode))
            .ToList()
            ?? new List<UnvalidatedCartLine>();

        return cart with { CustomerEmail = email, Lines = lines };
    }

    private async Task<CartValidationEvent> HandleValid(ValidatedCart cart)
    {
        var id = await _cartRepo.SaveValidatedAsync(cart);
        return new CartValidatedEvent(id, cart.Email.Value, cart.Total.Value);
    }

    private async Task<CartValidationEvent> HandleInvalid(InvalidatedCart cart)
    {
        var id = await _cartRepo.SaveInvalidatedAsync(cart);
        return new CartInvalidatedEvent(id, cart.Errors);
    }
}
