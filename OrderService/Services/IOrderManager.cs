using OrderService.Models;

namespace OrderService.Services;

public interface IOrderManager
{
    Task<OrderResponse> CreateOrderAsync(OrderRequest request);
}