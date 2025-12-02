using Microsoft.AspNetCore.Mvc;
using OnlineStore.Payment.Domain.Types;
using OnlineStore.Payment.Domain.Workflows;

namespace OnlineStore.Payment.Controllers;

[ApiController]
[Route("payments")]
public class PaymentController : ControllerBase
{
    private readonly ExecutePaymentWorkflow _workflow;

    public PaymentController(ExecutePaymentWorkflow workflow)
        => _workflow = workflow;

    [HttpPost("pay")]
    public async Task<IActionResult> Pay([FromBody] UnvalidatedPayment dto)
    {
        var ev = await _workflow.ExecuteAsync(dto);

        return ev switch
        {
            PaymentSucceededEvent e => Ok(new { e.PaymentId, e.OrderId, e.Amount, e.Method }),
            PaymentFailedEvent e => BadRequest(new { e.OrderId, e.Errors }),
            _ => StatusCode(500)
        };
    }
}
