using System.Globalization;
using Module5.OrderTracking.Data;
using Module5.OrderTracking.Models;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-IN");

Console.WriteLine("=== Customer Order Tracking (SQLite) ===\n");

using var database = new Database("orders.db");
database.CreateSchema();
var store = new OrderStore(database);

Console.WriteLine("Schema created: Orders (Id, Customer, Product, Amount, Status, CreatedAt)\n");

var ids = new[]
{
    store.Add("Mahalakshmi D", "Wireless Mouse", 799m, "Delivered"),
    store.Add("Mahalakshmi D", "Mechanical Keyboard", 3499m, "Paid"),
    store.Add("Hari Prasath S", "Noise-Cancelling Headphones", 4999m, "Pending"),
    store.Add("Kavya S", "Cotton Kurta", 1299m, "Delivered"),
    store.Add("Gokulnath J", "Running Shoes", 2999m, "Cancelled"),
    store.Add("Renuka G", "LED Desk Lamp", 1499m, "Paid")
};

Console.WriteLine($"Inserted {ids.Length} orders (ids {string.Join(", ", ids)})\n");

Console.WriteLine("All orders");
Print(store.GetAll());

store.UpdateAmount(3, 6999m);
Console.WriteLine("\nOrder #3 price updated to ₹6,999.00");
store.UpdateStatus(3, "Paid");
Console.WriteLine("Order #3 marked Paid");
Console.WriteLine($"Order #3 now: {store.GetById(3)?.Amount:C} / {store.GetById(3)?.Status}");

Console.WriteLine("\nTotal spend per customer (cancelled orders excluded)");
foreach (var row in store.TotalsPerCustomer())
{
    Console.WriteLine($"  {row.Customer,-16} {row.Orders} order(s)  {row.Total,10:C}");
}

Console.WriteLine("\nSearch: customer contains 'mahalakshmi'");
Print(store.SearchByCustomer("mahalakshmi"));

var affected = store.ApplyBulkIncrease(5m);
Console.WriteLine($"\nTransaction: +5% applied to {affected} non-cancelled order(s)");

store.Delete(1);
Console.WriteLine("Order #1 deleted\n");

Console.WriteLine("Final orders");
Print(store.GetAll());

static void Print(IEnumerable<Order> orders)
{
    foreach (var order in orders)
    {
        Console.WriteLine(
            $"  #{order.Id,-2} {order.Customer,-16} {order.Product,-28} {order.Amount,9:C}  {order.Status,-10} {order.CreatedAt:dd MMM yyyy}");
    }
}
