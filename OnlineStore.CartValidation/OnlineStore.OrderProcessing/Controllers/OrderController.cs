using Microsoft.AspNetCore.Mvc;
using OnlineStore.OrderProcessing.Domain.Types;
using OnlineStore.OrderProcessing.Domain.Workflows;

namespace OnlineStore.OrderProcessing.Controllers;

[ApiController]
[Route("orders")]
public class OrderController : ControllerBase
{
    private readonly ProcessOrderWorkflow _workflow;

    public OrderController(ProcessOrderWorkflow workflow)
        => _workflow = workflow;

    // Acceptă acum și liniile comenzii în body
    [HttpPost("process")]
    public async Task<IActionResult> ProcessOrder([FromBody] UnvalidatedOrder dto)
    {
        var ev = await _workflow.ExecuteAsync(dto);

        return ev switch
        {
            OrderProcessedEvent e => Ok(new 
            { 
                e.OrderId, 
                e.CartId, 
                e.CustomerEmail, 
                e.Total 
            }),

            OrderFailedEvent e => BadRequest(new 
            { 
                e.CartId, 
                e.Errors 
            }),

            _ => StatusCode(500)
        };
    }
}