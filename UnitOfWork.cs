namespace dapper_unitofwork
{
  using System;
  using System.Data;
  using System.Data.Common;
  using System.Threading;
  using System.Threading.Tasks;
  using Repositories.Implementations;
  using Repositories.Interfaces;

  public class UnitOfWork : IUnitOfWork
  {
    private IDbConnection _connection;
    private IDbTransaction _transaction;
    private ICategoryRepository _categoryRepository;
    private ICustomerRepository _customerRepository;
    private IEmployeeRepository _employeeRepository;
    private IOrderRepository _orderRepository;
    private IProductRepository _productRepository;
    private IRegionRepository _regionRepository;
    private IShipperRepository _shipperRepository;
    private ISupplierRepository _supplierRepository;
    private ITerritoryRepository _territoryRepository;
    
    private bool _disposed;

    public UnitOfWork(IDbConnection connection)
    {
      _connection = connection ?? throw new ArgumentNullException(nameof(connection));
      if (_connection.State != ConnectionState.Open)
      {
        _connection.Open();
      }
      _transaction = _connection.BeginTransaction();
    }

    private UnitOfWork(IDbConnection connection, IDbTransaction transaction)
    {
      _connection = connection ?? throw new ArgumentNullException(nameof(connection));
      _transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
    }

    public static async Task<UnitOfWork> CreateAsync(IDbConnection connection, CancellationToken cancellationToken = default)
    {
      ArgumentNullException.ThrowIfNull(connection);

      if (connection is DbConnection dbConnection && dbConnection.State != ConnectionState.Open)
      {
        await dbConnection.OpenAsync(cancellationToken);
      }
      else if (connection.State != ConnectionState.Open)
      {
        connection.Open();
      }

      var transaction = connection is DbConnection dbConn
        ? await dbConn.BeginTransactionAsync(cancellationToken)
        : connection.BeginTransaction();

      return new UnitOfWork(connection, transaction);
    }

    public ICategoryRepository CategoryRepository => _categoryRepository ??= new CategoryRepository(_transaction);
    public ICustomerRepository CustomerRepository => _customerRepository ??= new CustomerRepository(_transaction);
    public IEmployeeRepository EmployeeRepository  => _employeeRepository ??= new EmployeeRepository(_transaction);
    public IOrderRepository OrderRepository => _orderRepository ??= new OrderRepository(_transaction);
    public IProductRepository ProductRepository => _productRepository ??= new ProductRepository(_transaction);
    public IRegionRepository RegionRepository => _regionRepository ??= new RegionRepository(_transaction);
    public IShipperRepository ShipperRepository => _shipperRepository ??= new ShipperRepository(_transaction);
    public ISupplierRepository SupplierRepository => _supplierRepository ??= new SupplierRepository(_transaction);
    public ITerritoryRepository TerritoryRepository => _territoryRepository ??= new TerritoryRepository(_transaction);
    
    public void Commit()
    {
      try
      {
        _transaction.Commit();
      }
      catch
      {
        _transaction.Rollback();
        throw;
      }
      finally
      {
        _transaction.Dispose();
        _transaction = _connection.BeginTransaction();
        ResetRepositories();
      }
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
      try
      {
        if (_transaction is DbTransaction dbTransaction)
        {
          await dbTransaction.CommitAsync(cancellationToken);
        }
        else
        {
          _transaction.Commit();
        }
      }
      catch
      {
        if (_transaction is DbTransaction dbTransaction)
        {
          await dbTransaction.RollbackAsync(cancellationToken);
        }
        else
        {
          _transaction.Rollback();
        }
        throw;
      }
      finally
      {
        if (_transaction is IAsyncDisposable asyncDisposableTx)
        {
          await asyncDisposableTx.DisposeAsync();
        }
        else
        {
          _transaction?.Dispose();
        }

        if (_connection is DbConnection dbConnection)
        {
          _transaction = await dbConnection.BeginTransactionAsync(cancellationToken);
        }
        else
        {
          _transaction = _connection.BeginTransaction();
        }

        ResetRepositories();
      }
    }

    private void ResetRepositories()
    {
      _categoryRepository = null;
      _customerRepository = null;
      _employeeRepository = null;
      _orderRepository = null;
      _productRepository = null;
      _regionRepository = null;
      _shipperRepository = null;
      _supplierRepository = null;
      _territoryRepository = null;
    }

    public void Dispose()
    {
      Dispose(true);
      GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
      if (_disposed)
      {
        return;
      }
    
      _disposed = true;
      
      if(!disposing)
      {
        return;
      }

      _transaction?.Dispose();
      _transaction = null;
      _connection?.Dispose();
      _connection = null;
    }

    public async ValueTask DisposeAsync()
    {
      await DisposeAsyncCore();
      Dispose(false);
      GC.SuppressFinalize(this);
    }

    private async ValueTask DisposeAsyncCore()
    {
      if (_disposed)
      {
        return;
      }

      _disposed = true;

      if (_transaction is IAsyncDisposable asyncDisposableTx)
      {
        await asyncDisposableTx.DisposeAsync();
      }
      else
      {
        _transaction?.Dispose();
      }
      _transaction = null;

      if (_connection is IAsyncDisposable asyncDisposableConn)
      {
        await asyncDisposableConn.DisposeAsync();
      }
      else
      {
        _connection?.Dispose();
      }
      _connection = null;
    }

    ~UnitOfWork()
    {
      Dispose(false);
    }

  }
  
}
