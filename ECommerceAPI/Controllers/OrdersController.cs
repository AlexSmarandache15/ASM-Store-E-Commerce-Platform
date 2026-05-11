using ECommerceAPI.DTOs;
using ECommerceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
/// <author>alex_smarandache</author>
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// POST /api/orders/checkout — Places an order.
    /// Price is RECALCULATED server-side; the client total is never trusted.
    /// </summary>
    [HttpPost("checkout")]
    [Authorize]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ShippingAddress))
            return BadRequest(new { message = "Shipping address is required." });

        if (request.Items == null || request.Items.Count == 0)
            return BadRequest(new { message = "Cart cannot be empty." });

        var result = await _orderService.PlaceOrderAsync(request);
        if (result == null)
            return BadRequest(new { message = "One or more products are invalid." });

        return CreatedAtAction(nameof(GetOrderDetails), new { id = result.OrderId }, result);
    }

    /// <summary>GET /api/orders/user/{userId} — Returns all orders for a user.</summary>
    [HttpGet("user/{userId:int}")]
    [Authorize]
    public async Task<IActionResult> GetUserOrders(int userId)
    {
        var orders = await _orderService.GetOrdersByUserAsync(userId);
        return Ok(orders);
    }

    /// <summary>GET /api/orders/{id} — Returns order details including line items.</summary>
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetOrderDetails(int id)
    {
        var order = await _orderService.GetOrderDetailsAsync(id);
        if (order == null) return NotFound(new { message = $"Order {id} not found." });
        return Ok(order);
    }
}
