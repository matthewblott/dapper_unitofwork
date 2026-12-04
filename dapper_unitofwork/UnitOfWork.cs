namespace dapper_unitofwork;

using System;
using System.Data.Common;
using Repositories.Implementations;
using Repositories.Interfaces;

public class UnitOfWork : IUnitOfWork
{
  private DbConnection _connection;
  private DbTransaction _transaction;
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

  public UnitOfWork(DbConnection connection)
  {
    _connection = connection;
    _connection.Open();
    _transaction = _connection.BeginTransaction();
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
        await dbTransaction.CommitAsync(cancellationToken);
      else
        _transaction.Commit();
    }
    catch
    {
      if (_transaction is DbTransaction dbTransaction)
        await dbTransaction.RollbackAsync(cancellationToken);
      else
        _transaction.Rollback();

      throw;
    }
    finally
    {
      if (_transaction is IAsyncDisposable asyncDisposableTx)
        await asyncDisposableTx.DisposeAsync();
      else
        _transaction?.Dispose();

      _transaction = _connection is DbConnection dbConnection
        ? await dbConnection.BeginTransactionAsync(cancellationToken)
        : _connection.BeginTransaction();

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

  ~UnitOfWork()
  {
    Dispose(false);
  }

}
