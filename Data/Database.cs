using Microsoft.Data.Sqlite;

namespace Module5.OrderTracking.Data;

/// <summary>Owns the SQLite connection and creates the schema.</summary>
public sealed class Database : IDisposable
{
    private readonly SqliteConnection _connection;

    public Database(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, fileName);

        if (File.Exists(path))
        {
            File.Delete(path);
        }

        _connection = new SqliteConnection($"Data Source={path}");
        _connection.Open();

        Execute("PRAGMA foreign_keys = ON;");
    }

    public SqliteConnection Connection => _connection;

    public void CreateSchema()
    {
        Execute("""
            CREATE TABLE IF NOT EXISTS Orders (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Customer  TEXT    NOT NULL,
                Product   TEXT    NOT NULL,
                Amount    REAL    NOT NULL CHECK (Amount > 0),
                Status    TEXT    NOT NULL DEFAULT 'Pending'
                                  CHECK (Status IN ('Pending', 'Paid', 'Shipped', 'Delivered', 'Cancelled')),
                CreatedAt TEXT    NOT NULL
            );

            CREATE INDEX IF NOT EXISTS IX_Orders_Customer ON Orders (Customer);
            """);
    }

    private void Execute(string sql)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public void Dispose() => _connection.Dispose();
}
