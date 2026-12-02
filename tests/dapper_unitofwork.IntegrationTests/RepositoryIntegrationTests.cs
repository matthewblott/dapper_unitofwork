namespace dapper_unitofwork.IntegrationTests
{
  using System;
  using System.Data.SQLite;
  using System.ComponentModel.DataAnnotations;
  using System.Threading;
  using System.Threading.Tasks;
  using Entities;
  using Repositories.Implementations;
  using Repositories.Interfaces;
  using Xunit;

  public class RepositoryIntegrationTests
  {
    [Fact]
    public void AddAndFindRoundTripsNullableProductProperties()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Products (
          ProductId INTEGER PRIMARY KEY AUTOINCREMENT,
          ProductName TEXT,
          SupplierId INTEGER,
          CategoryId INTEGER,
          QuantityPerUnit TEXT,
          UnitPrice NUMERIC,
          UnitsInStock INTEGER,
          UnitsOnOrder INTEGER,
          ReorderLevel INTEGER,
          Discontinued TEXT
        );
        """);
      var dialect = new RecordingSqlDialect();
      using var work = new UnitOfWork(connection, dialect);
      var product = new Product
      {
        ProductName = "Test product",
        SupplierId = 12,
        CategoryId = 7,
        UnitPrice = 20m,
        UnitsInStock = 15,
        UnitsOnOrder = 4,
        ReorderLevel = 2,
        Discontinued = true,
      };

      var id = work.ProductRepository.Add(product);
      product.ProductId = Convert.ToInt32(id);
      product.UnitPrice = 21m;
      work.ProductRepository.Update(product);
      var saved = work.ProductRepository.Find(id);

      Assert.Equal(12, saved.SupplierId);
      Assert.Equal(7, saved.CategoryId);
      Assert.Equal(21m, saved.UnitPrice);
      Assert.Equal((short)15, saved.UnitsInStock);
      Assert.Equal((short)4, saved.UnitsOnOrder);
      Assert.Equal((short)2, saved.ReorderLevel);
      Assert.True(saved.Discontinued);
    }

    [Fact]
    public void RepositoryReferenceResolvesTransactionAfterCommit()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Categories (
          CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
          CategoryName TEXT,
          Description TEXT
        );
        """);
      using var work = new UnitOfWork(connection);
      var repository = work.CategoryRepository;
      repository.Add(new Category { CategoryName = "First" });
      work.Commit();

      var secondId = repository.Add(new Category { CategoryName = "Second" });
      work.Commit();

      Assert.NotNull(repository.Find(secondId));
    }

    [Fact]
    public void SynchronousRollbackLeavesTheUnitOfWorkReusable()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Categories (
          CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
          CategoryName TEXT,
          Description TEXT
        );
        """);
      using var work = new UnitOfWork(connection);
      var repository = work.CategoryRepository;
      repository.Add(new Category { CategoryName = "Rolled back" });

      work.Rollback();

      Assert.Empty(repository.All());
      repository.Add(new Category { CategoryName = "Committed" });
      work.Commit();
    }

    [Fact]
    public void UnitOfWorkAndRepositoriesRejectUseAfterDisposal()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Categories (
          CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
          CategoryName TEXT,
          Description TEXT
        );
        """);
      var work = new UnitOfWork(connection);
      var repository = work.CategoryRepository;

      work.Dispose();

      Assert.Throws<ObjectDisposedException>(() => work.Commit());
      Assert.Throws<ObjectDisposedException>(() => _ = work.CategoryRepository);
      Assert.Throws<ObjectDisposedException>(() => repository.All());
    }

    [Fact]
    public void GeneratedIdentitySupportsValuesAboveInt32()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Categories (
          CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
          CategoryName TEXT,
          Description TEXT
        );
        INSERT INTO sqlite_sequence(name, seq) VALUES ('Categories', 2147483648);
        """);
      using var work = new UnitOfWork(connection);

      var id = work.CategoryRepository.Add(new Category { CategoryName = "Large id" });

      Assert.Equal(2147483649L, Convert.ToInt64(id));
    }

    [Fact]
    public void AssignedNumericKeyIsNotTreatedAsGenerated()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Regions (
          RegionID INTEGER PRIMARY KEY,
          RegionDescription TEXT NOT NULL
        );
        """);
      var dialect = new RecordingSqlDialect();
      using var work = new UnitOfWork(connection, dialect);
      var region = new Region { RegionId = 42, RegionDescription = "Assigned" };

      var id = work.RegionRepository.Add(region);

      Assert.Equal(42, id);
      Assert.Equal("Assigned", work.RegionRepository.Find(42).RegionDescription);
      Assert.True(dialect.RegionIdColumnMappingWasUsed);
    }

    [Fact]
    public void AddAndFindRoundTripsNullableDatesAndBinaryValues()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Employees (
          EmployeeId INTEGER PRIMARY KEY AUTOINCREMENT,
          LastName TEXT,
          FirstName TEXT,
          Title TEXT,
          TitleOfCourtesy TEXT,
          BirthDate DATE,
          HireDate DATE,
          Address TEXT,
          City TEXT,
          Region TEXT,
          PostalCode TEXT,
          Country TEXT,
          HomePhone TEXT,
          Extension TEXT,
          Photo BLOB,
          Notes TEXT,
          ReportsTo INTEGER,
          PhotoPath TEXT
        );
        """);
      using var work = new UnitOfWork(connection);
      var employee = new Employee
      {
        FirstName = "Test",
        BirthDate = new DateTime(2000, 1, 2),
        Photo = new byte[] { 1, 2, 3 },
      };

      var id = work.EmployeeRepository.Add(employee);
      var saved = work.EmployeeRepository.Find(id);

      Assert.Equal(new DateTime(2000, 1, 2), saved.BirthDate);
      Assert.Equal(new byte[] { 1, 2, 3 }, saved.Photo);
      Assert.Null(saved.HireDate);
      Assert.Null(saved.ReportsTo);
    }

    [Fact]
    public async Task AsyncCrudAndRollbackUseTheCurrentTransaction()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Categories (
          CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
          CategoryName TEXT,
          Description TEXT
        );
        """);
      await using var work = await UnitOfWork.CreateAsync(connection);
      var repository = work.CategoryRepository;
      var id = await repository.AddAsync(new Category { CategoryName = "Async" });

      Assert.Single(await repository.AllAsync());
      await work.RollbackAsync();
      Assert.Null(await repository.FindAsync(id));

      var committedId = await repository.AddAsync(new Category { CategoryName = "Committed" });
      await work.CommitAsync();
      Assert.NotNull(await repository.FindAsync(committedId));
    }

    [Fact]
    public async Task AsyncRepositoryHonorsCancellation()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Categories (
          CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
          CategoryName TEXT,
          Description TEXT
        );
        """);
      await using var work = await UnitOfWork.CreateAsync(connection);
      using var cancellationSource = new CancellationTokenSource();
      cancellationSource.Cancel();

      await Assert.ThrowsAnyAsync<OperationCanceledException>(
        () => work.CategoryRepository.AllAsync(cancellationSource.Token));
    }

    [Fact]
    public void ShipperHasExplicitTableAndIdentityMapping()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Shippers (
          ShipperId INTEGER PRIMARY KEY AUTOINCREMENT,
          CompanyName TEXT NOT NULL,
          Phone TEXT
        );
        """);
      using var work = new UnitOfWork(connection);

      var id = work.ShipperRepository.Add(new Shipper { CompanyName = "Carrier", Phone = "555-0100" });

      Assert.Equal("Carrier", work.ShipperRepository.Find(id).CompanyName);
    }

    [Fact]
    public void UnitOfWorkAcceptsAProviderSpecificSqlDialect()
    {
      using var connection = CreateConnection("""
        CREATE TABLE Categories (
          CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
          CategoryName TEXT,
          Description TEXT
        );
        """);
      var dialect = new RecordingSqlDialect();
      using var work = new UnitOfWork(connection, dialect);

      var id = work.CategoryRepository.Add(new Category { CategoryName = "Custom dialect" });
      Assert.NotNull(work.CategoryRepository.Find(id));

      Assert.True(dialect.QuoteIdentifierWasUsed);
      Assert.True(dialect.SelectColumnWasUsed);
      Assert.True(dialect.IdentitySqlWasUsed);
    }

    private static SQLiteConnection CreateConnection(string schema)
    {
      var connection = new SQLiteConnection("Data Source=:memory:;Version=3;New=True;");
      connection.Open();
      using var command = connection.CreateCommand();
      command.CommandText = schema;
      command.ExecuteNonQuery();
      return connection;
    }
  }

  internal sealed class RecordingSqlDialect : ISqlDialect
  {
    private readonly SqliteDialect _sqlite = new SqliteDialect();

    public bool QuoteIdentifierWasUsed { get; private set; }
    public bool SelectColumnWasUsed { get; private set; }
    public bool IdentitySqlWasUsed { get; private set; }

    public string QuoteIdentifier(string identifier)
    {
      QuoteIdentifierWasUsed = true;
      return _sqlite.QuoteIdentifier(identifier);
    }

    public bool RegionIdColumnMappingWasUsed { get; private set; }

    public string SelectColumn(string columnName, string propertyName, Type propertyType)
    {
      SelectColumnWasUsed = true;
      RegionIdColumnMappingWasUsed |= columnName == "RegionID" && propertyName == "RegionId";
      return _sqlite.SelectColumn(columnName, propertyName, propertyType);
    }

    public string AppendIdentityQuery(string insertSql, string keyColumn)
    {
      IdentitySqlWasUsed = true;
      return _sqlite.AppendIdentityQuery(insertSql, keyColumn);
    }
  }
}