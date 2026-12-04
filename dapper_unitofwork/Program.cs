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

// For use with async methods
using var tokenSource = new CancellationTokenSource();
var token = tokenSource.Token;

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

// This doesn't work because the Find method expects an Id to be of type integer
var foundCustomer = work.CustomerRepository.Find(customer.CustomerId);
Console.WriteLine($"Customer {foundCustomer.CompanyName} added successfully");
//
// // Update
// customer.CompanyName = GetRandomText();
// customer.ContactName = GetRandomText();
// work.CustomerRepository.Update(customer);
// work.Commit();
// Console.WriteLine($"Customer {customerId} updated successfully");
//
// // Delete
// work.CustomerRepository.Remove(customerId);
// work.Commit();
// Console.WriteLine($"Customer {customerId} deleted successfully");
//
// var asyncCustomerId = GetRandomText();
//
// // Add
// var asyncCustomer = new Customer {
//   CustomerId = asyncCustomerId,
//   CompanyName = GetRandomText(),
//   ContactName = GetRandomText(),
// };
//
// await work.CustomerRepository.AddAsync(asyncCustomer, token);
// await work.CommitAsync(token);
// Console.WriteLine($"[Async] Customer {asyncCustomer.CompanyName} added successfully");
//
// // Update
// asyncCustomer.CompanyName = GetRandomText();
// asyncCustomer.ContactName = GetRandomText();
// await work.CustomerRepository.UpdateAsync(asyncCustomer, token);
// await work.CommitAsync(token);
// Console.WriteLine($"[Async] Customer {asyncCustomer.CustomerId} updated successfully");
//
// // // Delete
// await work.CustomerRepository.RemoveAsync(asyncCustomer.CustomerId, token);
// await work.CommitAsync(token);
// Console.WriteLine($"[Async] Customer {asyncCustomer.CustomerId} deleted successfully");
//
// var category = new Category
// {
//   CategoryName = GetRandomText(),
//   Description = GetRandomText(),
// };
//
// // Add
// var categoryId = work.CategoryRepository.Add(category);
// work.Commit();
// Console.WriteLine($"Category {categoryId} added successfully");
//
// // FindAsync
// var task = work.CategoryRepository.FindAsync(categoryId, token);
// var categoryName = task.Result.CategoryName;
// Console.WriteLine($"Category {categoryName} found successfully");
//
// // Update
// category.CategoryName = GetRandomText();
// category.Description = GetRandomText();
// work.CategoryRepository.Update(category);
// work.Commit();
// Console.WriteLine($"Category {categoryId} updated successfully");
//
// // Delete
// work.CategoryRepository.Remove(categoryId);
// work.Commit();
// Console.WriteLine($"Category {categoryId} deleted successfully");
//
work.Dispose();

Utilities.Reset(connectionString);
