-- Schema used by the application (executed from Database.CreateSchema).
-- Kept here so the SQL can be reviewed on its own.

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
