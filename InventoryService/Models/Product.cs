namespace InventoryService.Models;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int AvailableQuantity { get; set; }
}