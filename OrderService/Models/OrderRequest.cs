namespace OrderService.Models;

public class OrderRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}