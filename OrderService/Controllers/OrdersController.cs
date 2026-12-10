using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderManager _orderManager;

    public OrdersController(IOrderManager orderManager)
    {
        _orderManager = orderManager;
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> CreateOrder([FromBody] OrderRequest request)
    {
        var result = await _orderManager.CreateOrderAsync(request);

        if (result.Status == "Rejected" &&
            (result.Message == "Customer name is required." || result.Message == "Quantity must be greater than zero."))
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}