using System.Text;
using System.Text.Json;
using OrderService.Models;

namespace OrderService.Services;

public class OrderManager : IOrderManager
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public OrderManager(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<OrderResponse> CreateOrderAsync(OrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            return new OrderResponse
            {
                OrderId = Guid.NewGuid(),
                CustomerName = request.CustomerName,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                Status = "Rejected",
                Message = "Customer name is required."
            };
        }

        if (request.Quantity <= 0)
        {
            return new OrderResponse
            {
                OrderId = Guid.NewGuid(),
                CustomerName = request.CustomerName,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                Status = "Rejected",
                Message = "Quantity must be greater than zero."
            };
        }

        var inventoryBaseUrl = _configuration["ServiceUrls:InventoryService"];
        var notificationBaseUrl = _configuration["ServiceUrls:NotificationService"];

        var client = _httpClientFactory.CreateClient();

        var inventoryRequest = new InventoryCheckRequest
        {
            ProductId = request.ProductId,
            Quantity = request.Quantity
        };

        var inventoryContent = new StringContent(
            JsonSerializer.Serialize(inventoryRequest),
            Encoding.UTF8,
            "application/json");

        var inventoryHttpResponse = await client.PostAsync(
            $"{inventoryBaseUrl}/api/inventory/check",
            inventoryContent);

        inventoryHttpResponse.EnsureSuccessStatusCode();

        var inventoryJson = await inventoryHttpResponse.Content.ReadAsStringAsync();

        var inventoryResult = JsonSerializer.Deserialize<InventoryCheckResponse>(
            inventoryJson,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (inventoryResult == null)
        {
            throw new Exception("Failed to read response from InventoryService.");
        }

        var orderId = Guid.NewGuid();
        string status;
        string message;

        if (inventoryResult.IsAvailable)
        {
            status = "Confirmed";
            message = $"Order {orderId} confirmed for {request.CustomerName}.";
        }
        else
        {
            status = "Rejected";
            message = $"Order {orderId} rejected for {request.CustomerName}: {inventoryResult.Message}";
        }

        var notificationRequest = new NotificationRequest
        {
            Recipient = request.CustomerName,
            Message = message
        };

        var notificationContent = new StringContent(
            JsonSerializer.Serialize(notificationRequest),
            Encoding.UTF8,
            "application/json");

        var notificationHttpResponse = await client.PostAsync(
            $"{notificationBaseUrl}/api/notifications",
            notificationContent);

        notificationHttpResponse.EnsureSuccessStatusCode();

        return new OrderResponse
        {
            OrderId = orderId,
            CustomerName = request.CustomerName,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            Status = status,
            Message = message
        };
    }
}