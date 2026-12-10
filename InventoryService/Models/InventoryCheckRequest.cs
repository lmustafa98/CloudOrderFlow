namespace InventoryService.Models;

public class InventoryCheckRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}