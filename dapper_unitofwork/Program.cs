using System.Data.SQLite;
using dapper_unitofwork;
using dapper_unitofwork.Entities;

var databasePath = Path.Combine(
  // AppContext.BaseDirectory,
  Directory.GetCurrentDirectory(),
  "storage",
  "northwind.sqlite3"
);

var connectionString = $"Data Source={databasePath}";

static string GetRandomText() => Guid.NewGuid().ToString().Substring(0, 5).ToUpper();

using var work = new UnitOfWork(new SQLiteConnection(connectionString));

// ======================================================================================
// Customer examples
// ======================================================================================

var customerId = GetRandomText();

// Add
var entity = new Customer {
  CustomerId = customerId,
  CompanyName = GetRandomText(),
  ContactName = GetRandomText(),
};
work.CustomerRepository.Add(entity);
work.Commit();
Console.WriteLine($"Customer {customerId} added successfully");

// Update
entity.CompanyName = GetRandomText();
entity.ContactName = GetRandomText();
work.CustomerRepository.Update(entity);
work.Commit();
Console.WriteLine($"Customer {customerId} updated successfully");

// Delete
work.CustomerRepository.Remove(customerId);
work.Commit();
Console.WriteLine($"Customer {customerId} deleted successfully");

// Custom queries
var countryName = "Germany";
var summaries = work.CustomerRepository.GetSummaries(countryName);

foreach(var summary in summaries)
{
  Console.WriteLine($"{summary.CompanyName} has {summary.OrderCount} orders.");
}

var customers = work.CustomerRepository.GetByCountry(countryName);

foreach(var customer in customers)
{
  Console.WriteLine($"{customer.CompanyName} is in {countryName}.");
}

// Paging
var page = work.CustomerRepository.Page(pageNumber: 3, pageSize: 20, orderBy: nameof(Customer.CompanyName));

foreach (var customer in page.Items)
{
  Console.WriteLine($"{customer.CompanyName} is in {countryName}.");
}
Console.WriteLine($"Page {page.PageNumber} of {page.TotalPages} ({page.TotalCount} rows)");

// ======================================================================================
// Category examples
// ======================================================================================

var category = new Category
{
  CategoryName = GetRandomText(),
  Description = GetRandomText(),
};

// Add
var categoryId = work.CategoryRepository.Add(category);
work.Commit();
Console.WriteLine($"Category {categoryId} added successfully");

// Update
category.CategoryName = GetRandomText();
category.Description = GetRandomText();
work.CategoryRepository.Update(category);
work.Commit();
Console.WriteLine($"Category {categoryId} updated successfully");

// Delete
work.CategoryRepository.Remove(categoryId);
work.Commit();
Console.WriteLine($"Category {categoryId} deleted successfully");

work.Dispose();

Utilities.Reset(connectionString);
