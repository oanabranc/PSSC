using Microsoft.AspNetCore.Mvc;
using OnlineStore.CartValidation.Domain.Types;
using OnlineStore.CartValidation.Domain.Workflows;

namespace OnlineStore.CartValidation.Controllers;

[ApiController]
[Route("cart")]
public class CartController : ControllerBase
{
    private readonly ValidateCartWorkflow _workflow;

    public CartController(ValidateCartWorkflow workflow)
        => _workflow = workflow;

    [HttpPost("validate")]
    public async Task<IActionResult> ValidateCart([FromBody] UnvalidatedCart dto)
    {
        var ev = await _workflow.ExecuteAsync(dto);

        return ev switch
        {
            CartValidatedEvent e => Ok(new { e.CartId, e.CustomerEmail, e.Total }),
            CartInvalidatedEvent e => BadRequest(new { e.CartId, e.Errors }),
            _ => StatusCode(500)
        };
    }
}
