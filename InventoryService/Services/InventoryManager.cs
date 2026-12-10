using InventoryService.Models;

namespace InventoryService.Services;

public class InventoryManager : IInventoryManager
{
    private static readonly List<Product> Products =
    [
        new Product { ProductId = 1, Name = "Laptop", AvailableQuantity = 10 },
        new Product { ProductId = 2, Name = "Mouse", AvailableQuantity = 25 },
        new Product { ProductId = 3, Name = "Keyboard", AvailableQuantity = 15 }
    ];

    public List<Product> GetProducts()
    {
        return Products;
    }

    public InventoryCheckResponse CheckAndReserve(InventoryCheckRequest request)
    {
        var product = Products.FirstOrDefault(p => p.ProductId == request.ProductId);

        if (product is null)
        {
            return new InventoryCheckResponse
            {
                ProductId = request.ProductId,
                RequestedQuantity = request.Quantity,
                IsAvailable = false,
                Message = "Product not found."
            };
        }

        if (request.Quantity <= 0)
        {
            return new InventoryCheckResponse
            {
                ProductId = request.ProductId,
                RequestedQuantity = request.Quantity,
                IsAvailable = false,
                Message = "Quantity must be greater than zero."
            };
        }

        if (product.AvailableQuantity < request.Quantity)
        {
            return new InventoryCheckResponse
            {
                ProductId = request.ProductId,
                RequestedQuantity = request.Quantity,
                IsAvailable = false,
                Message = "Insufficient stock."
            };
        }

        product.AvailableQuantity -= request.Quantity;

        return new InventoryCheckResponse
        {
            ProductId = request.ProductId,
            RequestedQuantity = request.Quantity,
            IsAvailable = true,
            Message = "Inventory reserved successfully."
        };
    }
}