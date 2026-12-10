using InventoryService.Models;

namespace InventoryService.Services;

public interface IInventoryManager
{
    List<Product> GetProducts();
    InventoryCheckResponse CheckAndReserve(InventoryCheckRequest request);
}