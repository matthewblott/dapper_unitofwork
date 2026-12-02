# dapper_unitofwork

Boilerplate for unit of work pattern. No configuration or database setup required. It uses a Sqlite database in the project file so the examples run smoothly.
 
Repository table and key mappings are explicit on the entity types. The default SQL dialect quotes identifiers and uses SQLite-specific SQL to return generated IDs:
```
select last_insert_rowid();
```

Pass an `ISqlDialect` to `UnitOfWork` when using a different database provider. A dialect supplies identifier quoting, select-column handling, and generated-ID SQL.

### Getting Started

It runs as a console app so you can just do the following:

```
git clone https://github.com/matthewblott/dapper_unitofwork
cd dapper_unitofwork
dotnet run
```
You should then see something like the following in your terminal:

```
Customer 2EF20 added successfully
Customer 2EF20 updated successfully
Customer 2EF20 deleted successfully
```

You can set a breakpoint in the ```Main``` method and step through the code which is pretty straightforward:

```c#

...

using var work = new UnitOfWork(new SQLiteConnection(connectionString));

var id = "ABCDE";

// Add
var entity = new Customer 
{
  CustomerId = id,
  CompanyName = "Some Company Name",
  ContactName = "Some Contact Name",
};

work.CustomerRepository.Add(entity);
work.Commit();

Console.WriteLine($"Customer {id} added successfully");

...

```

### Change Database Vendor

Pass the appropriate `IDbConnection` when constructing a `UnitOfWork`. The unit of work takes ownership of that connection, opens it if needed, and rolls back an outstanding transaction when disposed. After `Commit` or `Rollback`, a new transaction is created lazily when the next repository operation runs. Repositories already obtained from the unit of work resolve that current transaction, but the unit of work is not thread-safe and should not be used concurrently.

The synchronous repository API remains available. Async repository methods accept a `CancellationToken`, and `UnitOfWork.CreateAsync(DbConnection)` plus `CommitAsync`, `RollbackAsync`, and `DisposeAsync` provide asynchronous lifecycle methods when supported by the connection provider. Async APIs do not guarantee nonblocking I/O; check the behavior of the selected provider, especially for SQLite.
