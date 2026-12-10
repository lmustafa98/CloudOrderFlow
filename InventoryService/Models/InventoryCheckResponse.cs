namespace InventoryService.Models;

public class InventoryCheckResponse
{
    public int ProductId { get; set; }
    public int RequestedQuantity { get; set; }
    public bool IsAvailable { get; set; }
    public string Message { get; set; } = string.Empty;
}