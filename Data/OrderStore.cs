using Microsoft.Data.Sqlite;
using Module5.OrderTracking.Models;

namespace Module5.OrderTracking.Data;

/// <summary>
/// ADO.NET data access: every value goes through a parameter, and the bulk update
/// runs inside a real transaction.
/// </summary>
public class OrderStore
{
    private readonly SqliteConnection _connection;

    public OrderStore(Database database) => _connection = database.Connection;

    public int Add(string customer, string product, decimal amount, string status = "Pending")
    {
        using var command = _connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Orders (Customer, Product, Amount, Status, CreatedAt)
            VALUES (@customer, @product, @amount, @status, @createdAt);
            SELECT last_insert_rowid();
            """;

        command.Parameters.AddWithValue("@customer", customer);
        command.Parameters.AddWithValue("@product", product);
        command.Parameters.AddWithValue("@amount", (double)amount);
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@createdAt", DateTime.UtcNow.ToString("O"));

        return Convert.ToInt32((long)command.ExecuteScalar()!);
    }

    public void UpdateAmount(int id, decimal amount)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = "UPDATE Orders SET Amount = @amount WHERE Id = @id;";
        command.Parameters.AddWithValue("@amount", (double)amount);
        command.Parameters.AddWithValue("@id", id);

        if (command.ExecuteNonQuery() == 0)
        {
            throw new InvalidOperationException($"Order #{id} was not found.");
        }
    }

    public void UpdateStatus(int id, string status)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = "UPDATE Orders SET Status = @status WHERE Id = @id;";
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@id", id);

        if (command.ExecuteNonQuery() == 0)
        {
            throw new InvalidOperationException($"Order #{id} was not found.");
        }
    }

    public void Delete(int id)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = "DELETE FROM Orders WHERE Id = @id;";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public Order? GetById(int id)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Customer, Product, Amount, Status, CreatedAt
            FROM Orders
            WHERE Id = @id;
            """;
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadOrder(reader) : null;
    }

    public List<Order> GetAll()
    {
        using var command = _connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Customer, Product, Amount, Status, CreatedAt
            FROM Orders
            ORDER BY Id;
            """;

        var orders = new List<Order>();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            orders.Add(ReadOrder(reader));
        }

        return orders;
    }

    /// <summary>GROUP BY + aggregate: total and count of orders per customer.</summary>
    public List<CustomerTotal> TotalsPerCustomer()
    {
        using var command = _connection.CreateCommand();
        command.CommandText = """
            SELECT Customer,
                   COUNT(*)   AS Orders,
                   SUM(Amount) AS Total
            FROM Orders
            WHERE Status <> 'Cancelled'
            GROUP BY Customer
            ORDER BY Total DESC;
            """;

        var totals = new List<CustomerTotal>();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            totals.Add(new CustomerTotal(
                reader.GetString(0),
                reader.GetInt32(1),
                Math.Round((decimal)reader.GetDouble(2), 2)));
        }

        return totals;
    }

    /// <summary>Parameterised LIKE search, safe against SQL injection.</summary>
    public List<Order> SearchByCustomer(string customer)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Customer, Product, Amount, Status, CreatedAt
            FROM Orders
            WHERE Customer LIKE @pattern ESCAPE '\'
            ORDER BY Amount DESC;
            """;
        command.Parameters.AddWithValue("@pattern", $"%{EscapeLike(customer)}%");

        var orders = new List<Order>();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            orders.Add(ReadOrder(reader));
        }

        return orders;
    }

    /// <summary>Applies a percentage to every non-cancelled order inside one transaction.</summary>
    public int ApplyBulkIncrease(decimal percent)
    {
        using var transaction = _connection.BeginTransaction();

        try
        {
            using var command = _connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                UPDATE Orders
                SET Amount = ROUND(Amount * (1 + @rate), 2)
                WHERE Status <> 'Cancelled';
                """;
            command.Parameters.AddWithValue("@rate", (double)(percent / 100m));

            var affected = command.ExecuteNonQuery();
            transaction.Commit();
            return affected;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static Order ReadOrder(SqliteDataReader reader) => new(
        reader.GetInt32(0),
        reader.GetString(1),
        reader.GetString(2),
        Math.Round((decimal)reader.GetDouble(3), 2),
        reader.GetString(4),
        DateTime.Parse(reader.GetString(5)));

    private static string EscapeLike(string value) =>
        value.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
}
