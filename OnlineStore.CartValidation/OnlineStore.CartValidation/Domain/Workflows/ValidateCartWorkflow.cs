using OnlineStore.CartValidation.Domain.Types;
using OnlineStore.CartValidation.Domain.Operations;
using OnlineStore.CartValidation.Infrastructure;
using System.Net.Http.Json;

namespace OnlineStore.CartValidation.Domain.Workflows;

public class ValidateCartWorkflow
{
    private readonly IProductRepository _productRepo;
    private readonly ICartRepository _cartRepo;
    private readonly ValidateCartOperation _operation;
    private readonly IHttpClientFactory _httpClientFactory;

    public ValidateCartWorkflow(
        IProductRepository productRepo,
        ICartRepository cartRepo,
        ValidateCartOperation operation,
        IHttpClientFactory httpClientFactory)
    {
        _productRepo = productRepo;
        _cartRepo = cartRepo;
        _operation = operation;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<CartValidationEvent> ExecuteAsync(UnvalidatedCart cart)
    {
        var normalizedCart = NormalizeCart(cart);
        var prices = await _productRepo.GetAllPricesAsync();

        var validationResult = _operation.Validate(normalizedCart, prices);
        var examState = _operation.Transform(validationResult);

        return validationResult switch
        {
            CartValidationResult.Valid v => await HandleValid(v.Cart),
            CartValidationResult.Invalid i => await HandleInvalid(i.Cart),
            _ => throw new InvalidOperationException()
        };
    }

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

        // SEND TO ORDER PROCESSING
        var client = _httpClientFactory.CreateClient("OrderProcessing");

        var orderDto = new
        {
            cartId = cart.CartId,
            customerEmail = cart.Email.Value,
            total = cart.Total.Value,
            lines = cart.Lines.Select(l => new
            {
                productCode = l.ProductId.Value,
                quantity = l.Quantity.Value,
                unitPrice = l.UnitPrice.Value
            }).ToList()
        };

        await client.PostAsJsonAsync("/orders/process", orderDto);

        return new CartValidatedEvent(
            id,
            cart.Email.Value,
            cart.Total.Value,
            cart.Lines.Select(l =>
                new CartValidatedLine(
                    l.ProductId.Value,
                    l.Quantity.Value,
                    l.UnitPrice.Value
                )
            ).ToList()
        );
    }

    private async Task<CartValidationEvent> HandleInvalid(InvalidatedCart cart)
    {
        var id = await _cartRepo.SaveInvalidatedAsync(cart);
        return new CartInvalidatedEvent(id, cart.Errors);
    }
}
