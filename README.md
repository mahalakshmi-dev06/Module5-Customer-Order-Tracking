# Module 5 — Customer Order Tracking

A console application that stores customer orders in SQLite and works with them through
plain ADO.NET: parameterised statements, an aggregate report, a `LIKE` search and a
transactional bulk update.

**Built by [Mahalakshmi D](https://github.com/mahalakshmi-dev06)**

[![CI](https://github.com/mahalakshmi-dev06/Module5-Customer-Order-Tracking/actions/workflows/ci.yml/badge.svg)](https://github.com/mahalakshmi-dev06/Module5-Customer-Order-Tracking/actions/workflows/ci.yml)

## SQL skills demonstrated

| Skill | Implementation |
| --- | --- |
| Schema design | `Orders` table with `CHECK` constraints and an index on `Customer` |
| Parameterised inserts | `@customer`, `@product`, `@amount`, `@status`, `@createdAt` |
| Updates & deletes | `UpdateAmount`, `UpdateStatus`, `Delete` |
| Aggregation | `COUNT(*)` + `SUM(Amount)` grouped by customer, excluding cancelled orders |
| Safe search | `LIKE @pattern` with `ESCAPE` and wildcard escaping |
| Transactions | `ApplyBulkIncrease` runs `BEGIN → UPDATE → COMMIT`, rolling back on error |
| Mapping | `SqliteDataReader` → `Order` / `CustomerTotal` records |

## Run

```bash
dotnet run
```

The app recreates `orders.db` under `bin/Debug/net8.0/` on every run, seeds six orders,
then walks through update → report → search → transaction → delete. Delete the database or
run again to start from the same seed.

## Sample output

```
Inserted 6 orders (ids 1, 2, 3, 4, 5, 6)

All orders
  #1  Mahalakshmi D     Wireless Mouse                ₹799.00  Delivered  12 Dec 2026
  #2  Mahalakshmi D     Mechanical Keyboard         ₹3,499.00  Paid       12 Dec 2026
  #3  Hari Prasath S    Noise-Cancelling Headphones ₹4,999.00  Pending    12 Dec 2026
  ...

Order #3 price updated to ₹6,999.00
Order #3 marked Paid

Total spend per customer (cancelled orders excluded)
  Mahalakshmi D    2 order(s)  ₹4,298.00
  Hari Prasath S   1 order(s)  ₹6,999.00
  ...

Transaction: +5% applied to 5 non-cancelled order(s)
Order #1 deleted
```

## Project structure

```
Program.cs                 # demo walkthrough
Models/Order.cs            # Order and CustomerTotal records
Data/Database.cs           # connection + schema creation
Data/OrderStore.cs         # ADO.NET CRUD, aggregation, search, transaction
database/schema.sql        # schema for review
```

Part of the C# module series: [1](https://github.com/mahalakshmi-dev06/Module1-Payment-Processing-System) ·
[2](https://github.com/mahalakshmi-dev06/Module2-Sales-Analytics) ·
[5](https://github.com/mahalakshmi-dev06/Module5-Customer-Order-Tracking) ·
[6](https://github.com/mahalakshmi-dev06/Module6-Student-Directory-API) ·
[8](https://github.com/mahalakshmi-dev06/Module8-Unit-Testing) ·
[9](https://github.com/mahalakshmi-dev06/Module9-Structured-Logging)
