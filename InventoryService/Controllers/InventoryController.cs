using InventoryService.Models;
using InventoryService.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController(IInventoryManager inventoryManager) : ControllerBase
{
    [HttpGet("products")]
    public ActionResult<List<Product>> GetProducts()
    {
        return Ok(inventoryManager.GetProducts());
    }

    [HttpPost("check")]
    public ActionResult<InventoryCheckResponse> CheckAndReserve([FromBody] InventoryCheckRequest request)
    {
        var result = inventoryManager.CheckAndReserve(request);
        return Ok(result);
    }
}