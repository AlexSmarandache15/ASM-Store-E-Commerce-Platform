namespace ECommerceAPI.DTOs;

public record RegisterRequest(string Name, string Email, string Password);

public record LoginRequest(string Email, string Password);

public record AuthResponse(string Token, string Name, string Email, int UserId);

public record CheckoutRequest(
    int UserId,
    string ShippingAddress,
    string City,
    string Country,
    string ZipCode,
    List<CartItemDto> Items
);

public record CartItemDto(int ProductId, int Quantity);

public record OrderResponse(
    int OrderId,
    decimal TotalPrice,
    string Status,
    DateTime CreatedAt
);
