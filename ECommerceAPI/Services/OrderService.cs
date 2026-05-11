using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;

namespace ECommerceAPI.Services;

public interface IOrderService
{
    Task<OrderResponse?> PlaceOrderAsync(CheckoutRequest request);
    Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId);
    Task<Order?> GetOrderDetailsAsync(int orderId);
}

/// <author>alex_smarandache</author>
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    /// <summary>
    /// Places an order by recalculating prices server-side.
    /// The frontend's price is ignored — totals are computed from the DB.
    /// </summary>
    public async Task<OrderResponse?> PlaceOrderAsync(CheckoutRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
            return null;

        // Fetch all products from DB to calculate real prices
        var productIds = request.Items.Select(i => i.ProductId).Distinct();
        var products = (await _productRepository.GetByIdsAsync(productIds))
            .ToDictionary(p => p.Id);

        // Validate all products exist
        foreach (var item in request.Items)
        {
            if (!products.ContainsKey(item.ProductId))
                return null;
        }

        // Server-side price calculation — never trust the client
        var orderItems = request.Items.Select(item => new OrderItem
        {
            ProductId = item.ProductId,
            ProductName = products[item.ProductId].Name,
            Quantity = item.Quantity,
            UnitPrice = products[item.ProductId].Price  // Always use DB price
        }).ToList();

        var totalPrice = orderItems.Sum(i => i.UnitPrice * i.Quantity);

        var order = new Order
        {
            UserId = request.UserId,
            ShippingAddress = request.ShippingAddress,
            City = request.City,
            Country = request.Country,
            ZipCode = request.ZipCode,
            TotalPrice = totalPrice,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        // Use a transaction to ensure atomicity
        await using var conn = _orderRepository.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync() as Microsoft.Data.SqlClient.SqlTransaction
            ?? throw new InvalidOperationException("Failed to begin SQL transaction.");

        try
        {
            var orderId = await _orderRepository.CreateOrderAsync(order, conn, tx);
            await _orderRepository.CreateOrderItemsAsync(orderId, orderItems, conn, tx);
            await tx.CommitAsync();

            return new OrderResponse(orderId, totalPrice, "Pending", order.CreatedAt);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId)
        => _orderRepository.GetOrdersByUserAsync(userId);

    public Task<Order?> GetOrderDetailsAsync(int orderId)
        => _orderRepository.GetOrderWithItemsAsync(orderId);
}
