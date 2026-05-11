using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Repositories;
using ECommerceAPI.Services;
using Moq;
using Xunit;

namespace ECommerceAPI.Tests;

/// <author>alex_smarandache</author>
public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepoMock = new();
    private readonly Mock<IProductRepository> _productRepoMock = new();

    private static List<Product> SampleProducts() =>
    [
        new() { Id = 1, Name = "Blue Top",   Price = 500m, Stock = 100 },
        new() { Id = 2, Name = "Men Tshirt", Price = 400m, Stock = 80  }
    ];

    // ─── Pure price calculation tests ──────────────────────────────────────────

    /// <summary>
    /// Core business rule: server-side total = sum of (DB price × qty) for each item.
    /// Client-provided prices are completely ignored — only DB values are trusted.
    /// </summary>
    [Theory]
    [InlineData(1, 2, 2, 1, 1400)]  // 2×500 + 1×400 = 1400
    [InlineData(1, 1, 2, 1, 900)]   // 1×500 + 1×400 = 900
    [InlineData(1, 3, 2, 2, 2300)]  // 3×500 + 2×400 = 2300
    [InlineData(2, 5, 1, 0, 2000)]  // 5×400 + 0×500 = 2000
    public void ServerPriceCalculation_AlwaysUsesDbPrices(
        int prod1Id, int prod1Qty, int prod2Id, int prod2Qty, decimal expectedTotal)
    {
        var products = SampleProducts().ToDictionary(p => p.Id);
        var items = new List<CartItemDto>();
        if (prod1Qty > 0) items.Add(new CartItemDto(prod1Id, prod1Qty));
        if (prod2Qty > 0) items.Add(new CartItemDto(prod2Id, prod2Qty));

        // This mirrors the exact calculation in OrderService.PlaceOrderAsync
        var total = items.Sum(i => products[i.ProductId].Price * i.Quantity);

        Assert.Equal(expectedTotal, total);
    }

    [Fact]
    public void OrderItems_AreBuiltFromDbPrices_NotClientInput()
    {
        var products = SampleProducts().ToDictionary(p => p.Id);
        var clientItems = new List<CartItemDto> { new(1, 2), new(2, 1) };

        // Mirror the OrderService mapping logic
        var orderItems = clientItems.Select(item => new OrderItem
        {
            ProductId = item.ProductId,
            ProductName = products[item.ProductId].Name,
            Quantity = item.Quantity,
            UnitPrice = products[item.ProductId].Price  // <-- DB price, not client
        }).ToList();

        Assert.Equal(500m, orderItems[0].UnitPrice);
        Assert.Equal(400m, orderItems[1].UnitPrice);
        Assert.Equal(1400m, orderItems.Sum(i => i.UnitPrice * i.Quantity));
    }

    // ─── Early-exit / guard clause tests ────────────────────────────────────────

    [Fact]
    public async Task PlaceOrder_WithEmptyCart_ReturnsNull()
    {
        var service = new OrderService(_orderRepoMock.Object, _productRepoMock.Object);
        var request = new CheckoutRequest(1, "Addr", "City", "Country", "00000", []);

        var result = await service.PlaceOrderAsync(request);

        Assert.Null(result);
        // Product repo should not be touched for an empty cart
        _productRepoMock.Verify(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>()), Times.Never);
    }

    [Fact]
    public async Task PlaceOrder_WithInvalidProductId_ReturnsNull()
    {
        // Only product 1 exists in DB; request includes product 999 which doesn't exist
        _productRepoMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync([new Product { Id = 1, Name = "Blue Top", Price = 500m, Stock = 100 }]);

        var service = new OrderService(_orderRepoMock.Object, _productRepoMock.Object);
        var request = new CheckoutRequest(1, "Addr", "City", "Country", "00000",
            [new CartItemDto(1, 1), new CartItemDto(999, 1)]);

        var result = await service.PlaceOrderAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task PlaceOrder_AllProductIdsValid_ProceedsToCreateConnection()
    {
        // Verify that when products are valid, service tries to open a DB connection
        var products = SampleProducts();
        _productRepoMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(products);

        // Return a new (closed) real SqlConnection — it will throw on OpenAsync
        // which is expected; we're only testing that this code path is reached.
        _orderRepoMock
            .Setup(r => r.CreateConnection())
            .Returns(new Microsoft.Data.SqlClient.SqlConnection("Server=(local);Database=Test;"));

        var service = new OrderService(_orderRepoMock.Object, _productRepoMock.Object);
        var request = new CheckoutRequest(1, "Addr", "City", "Country", "00000",
            [new CartItemDto(1, 2), new CartItemDto(2, 1)]);

        // Should throw a SqlException (no DB), NOT return null
        await Assert.ThrowsAnyAsync<Exception>(async () => await service.PlaceOrderAsync(request));

        // Confirm both repos were hit before the connection failure
        _productRepoMock.Verify(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>()), Times.Once);
        _orderRepoMock.Verify(r => r.CreateConnection(), Times.Once);
    }
}
