using Microsoft.Data.SqlClient;
using ECommerceAPI.Models;

namespace ECommerceAPI.Repositories;

public interface IOrderRepository
{
    Task<int> CreateOrderAsync(Order order, SqlConnection conn, SqlTransaction tx);
    Task CreateOrderItemsAsync(int orderId, IEnumerable<OrderItem> items, SqlConnection conn, SqlTransaction tx);
    Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId);
    Task<Order?> GetOrderWithItemsAsync(int orderId);
    SqlConnection CreateConnection();
}

/// <author>alex_smarandache</author>
public class OrderRepository : IOrderRepository
{
    private readonly string _connectionString;

    public OrderRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public SqlConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<int> CreateOrderAsync(Order order, SqlConnection conn, SqlTransaction tx)
    {
        const string sql = @"
            INSERT INTO Orders (UserId, ShippingAddress, City, Country, ZipCode, TotalPrice, Status, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES (@UserId, @ShippingAddress, @City, @Country, @ZipCode, @TotalPrice, @Status, @CreatedAt)";
        await using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddWithValue("@UserId", order.UserId);
        cmd.Parameters.AddWithValue("@ShippingAddress", order.ShippingAddress);
        cmd.Parameters.AddWithValue("@City", order.City);
        cmd.Parameters.AddWithValue("@Country", order.Country);
        cmd.Parameters.AddWithValue("@ZipCode", order.ZipCode);
        cmd.Parameters.AddWithValue("@TotalPrice", order.TotalPrice);
        cmd.Parameters.AddWithValue("@Status", order.Status);
        cmd.Parameters.AddWithValue("@CreatedAt", order.CreatedAt);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task CreateOrderItemsAsync(int orderId, IEnumerable<OrderItem> items, SqlConnection conn, SqlTransaction tx)
    {
        foreach (var item in items)
        {
            const string sql = @"
                INSERT INTO OrderItems (OrderId, ProductId, ProductName, Quantity, UnitPrice)
                VALUES (@OrderId, @ProductId, @ProductName, @Quantity, @UnitPrice)";
            await using var cmd = new SqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("@OrderId", orderId);
            cmd.Parameters.AddWithValue("@ProductId", item.ProductId);
            cmd.Parameters.AddWithValue("@ProductName", item.ProductName);
            cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
            cmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    public async Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId)
    {
        const string sql = "SELECT Id, UserId, ShippingAddress, City, Country, ZipCode, TotalPrice, Status, CreatedAt FROM Orders WHERE UserId = @UserId ORDER BY CreatedAt DESC";
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserId", userId);
        await using var reader = await cmd.ExecuteReaderAsync();
        var orders = new List<Order>();
        while (await reader.ReadAsync())
            orders.Add(MapOrder(reader));
        return orders;
    }

    public async Task<Order?> GetOrderWithItemsAsync(int orderId)
    {
        const string orderSql = "SELECT Id, UserId, ShippingAddress, City, Country, ZipCode, TotalPrice, Status, CreatedAt FROM Orders WHERE Id = @Id";
        const string itemSql = "SELECT Id, OrderId, ProductId, ProductName, Quantity, UnitPrice FROM OrderItems WHERE OrderId = @OrderId";

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        Order? order = null;
        await using (var cmd = new SqlCommand(orderSql, conn))
        {
            cmd.Parameters.AddWithValue("@Id", orderId);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                order = MapOrder(reader);
        }
        if (order == null) return null;

        await using (var cmd = new SqlCommand(itemSql, conn))
        {
            cmd.Parameters.AddWithValue("@OrderId", orderId);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                order.Items.Add(new OrderItem
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    ProductName = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitPrice = reader.GetDecimal(5)
                });
        }
        return order;
    }

    private static Order MapOrder(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        UserId = r.GetInt32(1),
        ShippingAddress = r.GetString(2),
        City = r.GetString(3),
        Country = r.GetString(4),
        ZipCode = r.GetString(5),
        TotalPrice = r.GetDecimal(6),
        Status = r.GetString(7),
        CreatedAt = r.GetDateTime(8)
    };
}
