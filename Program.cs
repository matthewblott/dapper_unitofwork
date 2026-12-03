namespace dapper_unitofwork
{
  using System;
  using System.Data.SQLite;
  using System.Threading.Tasks;
  using Entities;

  internal static class Program
  {
    private static async Task Main(string[] args)
    {
      RunCustomerCrudExample();
      RunCategoryCrudExample();

      await RunCustomerCrudExampleAsync();
      await RunCategoryCrudExampleAsync();
    }

    private static void RunCustomerCrudExample()
    {
      static string GetRandomText() => Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
      
      var connectionString = Utilities.GetDatabaseConnectionString();

      using var work = new UnitOfWork(new SQLiteConnection(connectionString));

      var id = GetRandomText();
      
      // Add
      var entity = new Customer {
        CustomerId = id,
        CompanyName = GetRandomText(),
        ContactName = GetRandomText(),
      };
      work.CustomerRepository.Add(entity);
      work.Commit();
      Console.WriteLine($"Customer {id} added successfully");

      // Update
      entity.CompanyName = GetRandomText();
      entity.ContactName = GetRandomText();
      work.CustomerRepository.Update(entity);
      work.Commit();
      Console.WriteLine($"Customer {id} updated successfully");

      // Delete
      work.CustomerRepository.Remove(id);
      work.Commit();
      Console.WriteLine($"Customer {id} deleted successfully");
    }

    private static void RunCategoryCrudExample()
    {
      static string GetRandomText() => Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
      
      var connectionString = Utilities.GetDatabaseConnectionString();
    
      using var work = new UnitOfWork(new SQLiteConnection(connectionString));
    
      var entity = new Category
      {
        CategoryName = GetRandomText(),
        Description = GetRandomText(),
      };

      // Add
      var id = work.CategoryRepository.Add(entity);
      work.Commit();
      Console.WriteLine($"Category {id} added successfully");
      
      // Update
      entity.CategoryName = GetRandomText();
      entity.Description = GetRandomText();
      work.CategoryRepository.Update(entity);
      work.Commit();
      Console.WriteLine($"Category {id} updated successfully");

      // Delete
      work.CategoryRepository.Remove(id);
      work.Commit();
      Console.WriteLine($"Category {id} deleted successfully");
    }

    private static async Task RunCustomerCrudExampleAsync()
    {
      static string GetRandomText() => Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
      
      var connectionString = Utilities.GetDatabaseConnectionString();

      await using var work = await UnitOfWork.CreateAsync(new SQLiteConnection(connectionString));

      var id = GetRandomText();
      
      // Add
      var entity = new Customer {
        CustomerId = id,
        CompanyName = GetRandomText(),
        ContactName = GetRandomText(),
      };
      await work.CustomerRepository.AddAsync(entity);
      await work.CommitAsync();
      Console.WriteLine($"[Async] Customer {id} added successfully");

      // Update
      entity.CompanyName = GetRandomText();
      entity.ContactName = GetRandomText();
      await work.CustomerRepository.UpdateAsync(entity);
      await work.CommitAsync();
      Console.WriteLine($"[Async] Customer {id} updated successfully");

      // Delete
      await work.CustomerRepository.RemoveAsync(id);
      await work.CommitAsync();
      Console.WriteLine($"[Async] Customer {id} deleted successfully");
    }

    private static async Task RunCategoryCrudExampleAsync()
    {
      static string GetRandomText() => Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
      
      var connectionString = Utilities.GetDatabaseConnectionString();
    
      await using var work = await UnitOfWork.CreateAsync(new SQLiteConnection(connectionString));
    
      var entity = new Category
      {
        CategoryName = GetRandomText(),
        Description = GetRandomText(),
      };

      // Add
      var id = await work.CategoryRepository.AddAsync(entity);
      await work.CommitAsync();
      Console.WriteLine($"[Async] Category {id} added successfully");
      
      // Update
      entity.CategoryName = GetRandomText();
      entity.Description = GetRandomText();
      await work.CategoryRepository.UpdateAsync(entity);
      await work.CommitAsync();
      Console.WriteLine($"[Async] Category {id} updated successfully");

      // Delete
      await work.CategoryRepository.RemoveAsync(id);
      await work.CommitAsync();
      Console.WriteLine($"[Async] Category {id} deleted successfully");
    }
  }
}
