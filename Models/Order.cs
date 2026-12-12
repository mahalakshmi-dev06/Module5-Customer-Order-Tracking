namespace Module5.OrderTracking.Models;

/// <summary>One customer order row from the database.</summary>
public record Order(
    int Id,
    string Customer,
    string Product,
    decimal Amount,
    string Status,
    DateTime CreatedAt);

/// <summary>Aggregated spend per customer.</summary>
public record CustomerTotal(string Customer, int Orders, decimal Total);
