using Microsoft.Data.SqlClient;
using ECommerceAPI.Models;

namespace ECommerceAPI.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids);
}

/// <author>alex_smarandache</author>
public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        const string sql = "SELECT Id, Name, Description, Price, Stock, Category, ImageUrl FROM Products WHERE Stock > 0 ORDER BY Id";
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        var products = new List<Product>();
        while (await reader.ReadAsync())
            products.Add(MapProduct(reader));
        return products;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string sql = "SELECT Id, Name, Description, Price, Stock, Category, ImageUrl FROM Products WHERE Id = @Id";
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;
        return MapProduct(reader);
    }

    public async Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = string.Join(",", ids.Select((_, i) => $"@id{i}"));
        var sql = $"SELECT Id, Name, Description, Price, Stock, Category, ImageUrl FROM Products WHERE Id IN ({idList})";
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        var idArray = ids.ToArray();
        for (int i = 0; i < idArray.Length; i++)
            cmd.Parameters.AddWithValue($"@id{i}", idArray[i]);
        await using var reader = await cmd.ExecuteReaderAsync();
        var products = new List<Product>();
        while (await reader.ReadAsync())
            products.Add(MapProduct(reader));
        return products;
    }

    private static Product MapProduct(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Name = r.GetString(1),
        Description = r.GetString(2),
        Price = r.GetDecimal(3),
        Stock = r.GetInt32(4),
        Category = r.GetString(5),
        ImageUrl = r.IsDBNull(6) ? string.Empty : r.GetString(6)
    };
}
