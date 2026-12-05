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

var customerId = GetRandomText();

// Add
var customer = new Customer {
  CustomerId = customerId,
  CompanyName = GetRandomText(),
  ContactName = GetRandomText(),
};
work.CustomerRepository.Add(customer);
work.Commit();
Console.WriteLine($"Customer {customerId} added successfully");

// Find
var foundCustomer = work.CustomerRepository.Find(customer.CustomerId);
Console.WriteLine($"Customer {foundCustomer.CompanyName} found successfully");

// Update
customer.CompanyName = GetRandomText();
customer.ContactName = GetRandomText();
work.CustomerRepository.Update(customer);
work.Commit();
Console.WriteLine($"Customer {customerId} updated successfully");

// Delete
work.CustomerRepository.Remove(customerId);
work.Commit();
Console.WriteLine($"Customer {customerId} deleted successfully");

var category = new Category
{
  CategoryName = GetRandomText(),
  Description = GetRandomText(),
};

// Add
var categoryId = work.CategoryRepository.Add(category);
work.Commit();
Console.WriteLine($"Category {categoryId} added successfully");

// Find
var foundCategory = work.CategoryRepository.Find(categoryId);
var categoryName = foundCategory.CategoryName;
Console.WriteLine($"Category {categoryName} found successfully");

// Update
category.CategoryName = GetRandomText();
category.Description = GetRandomText();
work.CategoryRepository.Update(category);
work.Commit();
Console.WriteLine($"Category {categoryName} updated successfully");

// Delete
work.CategoryRepository.Remove(categoryId);
work.Commit();
Console.WriteLine($"Category {categoryId} deleted successfully");

work.Dispose();

Utilities.Reset(connectionString);
