namespace dapper_unitofwork
{
  using System;
  using System.Data;
  using System.Data.Common;
  using System.Diagnostics;
  using System.Runtime.ExceptionServices;
  using System.Threading;
  using System.Threading.Tasks;
  using Repositories.Implementations;
  using Repositories.Interfaces;

  public class UnitOfWork : IAsyncUnitOfWork
  {
    private IDbConnection _connection;
    private IDbTransaction _transaction;
    private readonly ISqlDialect _dialect;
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
    private bool _faulted;

    public UnitOfWork(IDbConnection connection, ISqlDialect dialect = null)
    {
      _connection = connection ?? throw new ArgumentNullException(nameof(connection));
      _dialect = dialect ?? new SqliteDialect();

      try
      {
        if (_connection.State == ConnectionState.Closed)
        {
          _connection.Open();
        }

        if (_connection.State != ConnectionState.Open)
        {
          throw new InvalidOperationException("The supplied connection is not open.");
        }

        _transaction = _connection.BeginTransaction();
      }
      catch
      {
        try
        {
          _connection.Dispose();
        }
        catch
        {
        }

        _connection = null;
        throw;
      }
    }

    private UnitOfWork(IDbConnection connection, IDbTransaction transaction, ISqlDialect dialect)
    {
      _connection = connection;
      _transaction = transaction;
      _dialect = dialect;
    }

    public static Task<UnitOfWork> CreateAsync(DbConnection connection, CancellationToken cancellationToken = default) =>
      CreateAsync(connection, new SqliteDialect(), cancellationToken);

    public static async Task<UnitOfWork> CreateAsync(
      DbConnection connection,
      ISqlDialect dialect,
      CancellationToken cancellationToken = default)
    {
      if (connection == null)
      {
        throw new ArgumentNullException(nameof(connection));
      }

      if (dialect == null)
      {
        throw new ArgumentNullException(nameof(dialect));
      }

      try
      {
        if (connection.State == ConnectionState.Closed)
        {
          await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        }

        if (connection.State != ConnectionState.Open)
        {
          throw new InvalidOperationException("The supplied connection is not open.");
        }

        var transaction = await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        return new UnitOfWork(connection, transaction, dialect);
      }
      catch
      {
        try
        {
          await connection.DisposeAsync().ConfigureAwait(false);
        }
        catch
        {
        }

        throw;
      }
    }

    public ICategoryRepository CategoryRepository
    {
      get
      {
        EnsureUsable();
        return _categoryRepository ??= new CategoryRepository(GetRequiredTransaction, GetRequiredTransactionAsync, _dialect);
      }
    }

    public ICustomerRepository CustomerRepository
    {
      get
      {
        EnsureUsable();
        return _customerRepository ??= new CustomerRepository(GetRequiredTransaction, GetRequiredTransactionAsync, _dialect);
      }
    }

    public IEmployeeRepository EmployeeRepository
    {
      get
      {
        EnsureUsable();
        return _employeeRepository ??= new EmployeeRepository(GetRequiredTransaction, GetRequiredTransactionAsync, _dialect);
      }
    }

    public IOrderRepository OrderRepository
    {
      get
      {
        EnsureUsable();
        return _orderRepository ??= new OrderRepository(GetRequiredTransaction, GetRequiredTransactionAsync, _dialect);
      }
    }

    public IProductRepository ProductRepository
    {
      get
      {
        EnsureUsable();
        return _productRepository ??= new ProductRepository(GetRequiredTransaction, GetRequiredTransactionAsync, _dialect);
      }
    }

    public IRegionRepository RegionRepository
    {
      get
      {
        EnsureUsable();
        return _regionRepository ??= new RegionRepository(GetRequiredTransaction, GetRequiredTransactionAsync, _dialect);
      }
    }

    public IShipperRepository ShipperRepository
    {
      get
      {
        EnsureUsable();
        return _shipperRepository ??= new ShipperRepository(GetRequiredTransaction, GetRequiredTransactionAsync, _dialect);
      }
    }

    public ISupplierRepository SupplierRepository
    {
      get
      {
        EnsureUsable();
        return _supplierRepository ??= new SupplierRepository(GetRequiredTransaction, GetRequiredTransactionAsync, _dialect);
      }
    }

    public ITerritoryRepository TerritoryRepository
    {
      get
      {
        EnsureUsable();
        return _territoryRepository ??= new TerritoryRepository(GetRequiredTransaction, GetRequiredTransactionAsync, _dialect);
      }
    }

    public void Commit()
    {
      EnsureUsable();
      var transaction = _transaction;
      if (transaction == null)
      {
        return;
      }

      try
      {
        transaction.Commit();
      }
      catch
      {
        _faulted = true;
        _transaction = null;
        TryRollback(transaction);
        TryDispose(transaction);
        throw;
      }

      _transaction = null;
      TryDispose(transaction);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
      EnsureUsable();
      var transaction = _transaction;
      if (transaction == null)
      {
        return;
      }

      try
      {
        if (transaction is DbTransaction dbTransaction)
        {
          await dbTransaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
          transaction.Commit();
        }
      }
      catch
      {
        _faulted = true;
        _transaction = null;
        await TryRollbackAsync(transaction).ConfigureAwait(false);
        await TryDisposeAsync(transaction).ConfigureAwait(false);
        throw;
      }

      _transaction = null;
      await TryDisposeAsync(transaction).ConfigureAwait(false);
    }

    public void Rollback()
    {
      EnsureUsable();
      var transaction = _transaction;
      if (transaction == null)
      {
        return;
      }

      try
      {
        transaction.Rollback();
      }
      catch
      {
        _faulted = true;
        _transaction = null;
        TryDispose(transaction);
        throw;
      }

      _transaction = null;
      TryDispose(transaction);
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
      EnsureUsable();
      var transaction = _transaction;
      if (transaction == null)
      {
        return;
      }

      try
      {
        if (transaction is DbTransaction dbTransaction)
        {
          await dbTransaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
          transaction.Rollback();
        }
      }
      catch
      {
        _faulted = true;
        _transaction = null;
        await TryDisposeAsync(transaction).ConfigureAwait(false);
        throw;
      }

      _transaction = null;
      await TryDisposeAsync(transaction).ConfigureAwait(false);
    }

    private IDbTransaction GetRequiredTransaction()
    {
      EnsureUsable();
      return _transaction ??= _connection.BeginTransaction();
    }

    private async Task<IDbTransaction> GetRequiredTransactionAsync(CancellationToken cancellationToken)
    {
      EnsureUsable();
      if (_transaction != null)
      {
        return _transaction;
      }

      _transaction = _connection is DbConnection dbConnection
        ? await dbConnection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false)
        : _connection.BeginTransaction();
      return _transaction;
    }

    private void EnsureUsable()
    {
      if (_disposed)
      {
        throw new ObjectDisposedException(nameof(UnitOfWork));
      }

      if (_faulted)
      {
        throw new InvalidOperationException("The unit of work cannot be reused after a transaction failure.");
      }
    }

    public void Dispose()
    {
      if (_disposed)
      {
        return;
      }

      _disposed = true;
      var transaction = _transaction;
      var connection = _connection;
      _transaction = null;
      _connection = null;
      Exception failure = null;

      if (transaction != null)
      {
        try
        {
          transaction.Rollback();
        }
        catch (Exception exception)
        {
          failure = exception;
        }

        try
        {
          transaction.Dispose();
        }
        catch (Exception exception)
        {
          failure = Combine(failure, exception);
        }
      }

      try
      {
        connection?.Dispose();
      }
      catch (Exception exception)
      {
        failure = Combine(failure, exception);
      }

      Rethrow(failure);
    }

    public async ValueTask DisposeAsync()
    {
      if (_disposed)
      {
        return;
      }

      _disposed = true;
      var transaction = _transaction;
      var connection = _connection;
      _transaction = null;
      _connection = null;
      Exception failure = null;

      if (transaction != null)
      {
        try
        {
          await RollbackTransactionAsync(transaction, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
          failure = exception;
        }

        try
        {
          await DisposeTransactionAsync(transaction).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
          failure = Combine(failure, exception);
        }
      }

      try
      {
        if (connection is DbConnection dbConnection)
        {
          await dbConnection.DisposeAsync().ConfigureAwait(false);
        }
        else
        {
          connection?.Dispose();
        }
      }
      catch (Exception exception)
      {
        failure = Combine(failure, exception);
      }

      Rethrow(failure);
    }

    private static void TryRollback(IDbTransaction transaction)
    {
      try
      {
        transaction.Rollback();
      }
      catch (Exception exception)
      {
        Trace.TraceError("Rollback after transaction failure also failed: {0}", exception);
      }
    }

    private static async Task TryRollbackAsync(IDbTransaction transaction)
    {
      try
      {
        await RollbackTransactionAsync(transaction, CancellationToken.None).ConfigureAwait(false);
      }
      catch (Exception exception)
      {
        Trace.TraceError("Rollback after transaction failure also failed: {0}", exception);
      }
    }

    private static void TryDispose(IDbTransaction transaction)
    {
      try
      {
        transaction.Dispose();
      }
      catch (Exception exception)
      {
        Trace.TraceError("Transaction disposal after completion failed: {0}", exception);
      }
    }

    private static async Task TryDisposeAsync(IDbTransaction transaction)
    {
      try
      {
        await DisposeTransactionAsync(transaction).ConfigureAwait(false);
      }
      catch (Exception exception)
      {
        Trace.TraceError("Transaction disposal after completion failed: {0}", exception);
      }
    }

    private static Task RollbackTransactionAsync(IDbTransaction transaction, CancellationToken cancellationToken)
    {
      if (transaction is DbTransaction dbTransaction)
      {
        return dbTransaction.RollbackAsync(cancellationToken);
      }

      cancellationToken.ThrowIfCancellationRequested();
      transaction.Rollback();
      return Task.CompletedTask;
    }

    private static ValueTask DisposeTransactionAsync(IDbTransaction transaction) =>
      transaction is IAsyncDisposable asyncDisposable
        ? asyncDisposable.DisposeAsync()
        : DisposeSynchronously(transaction);

    private static ValueTask DisposeSynchronously(IDbTransaction transaction)
    {
      transaction.Dispose();
      return ValueTask.CompletedTask;
    }

    private static Exception Combine(Exception current, Exception next) =>
      current == null ? next : new AggregateException(current, next);

    private static void Rethrow(Exception exception)
    {
      if (exception != null)
      {
        ExceptionDispatchInfo.Capture(exception).Throw();
      }
    }
  }
}
