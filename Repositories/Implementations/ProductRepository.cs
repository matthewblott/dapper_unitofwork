namespace dapper_unitofwork.Repositories.Implementations
{
  using System;
  using System.Data;
  using System.Threading;
  using System.Threading.Tasks;
  using Entities;
  using Interfaces;

  public class ProductRepository : RepositoryBase<Product>, IProductRepository
  {
    public ProductRepository(IDbTransaction transaction) : base(transaction) { }

    internal ProductRepository(
      Func<IDbTransaction> transactionFactory,
      Func<CancellationToken, Task<IDbTransaction>> asyncTransactionFactory,
      ISqlDialect dialect) : base(transactionFactory, asyncTransactionFactory, dialect) { }
  }

  public class RegionRepository : RepositoryBase<Region>, IRegionRepository
  {
    public RegionRepository(IDbTransaction transaction) : base(transaction) { }

    internal RegionRepository(
      Func<IDbTransaction> transactionFactory,
      Func<CancellationToken, Task<IDbTransaction>> asyncTransactionFactory,
      ISqlDialect dialect) : base(transactionFactory, asyncTransactionFactory, dialect) { }
  }
  
  public class ShipperRepository : RepositoryBase<Shipper>, IShipperRepository
  {
    public ShipperRepository(IDbTransaction transaction) : base(transaction) { }

    internal ShipperRepository(
      Func<IDbTransaction> transactionFactory,
      Func<CancellationToken, Task<IDbTransaction>> asyncTransactionFactory,
      ISqlDialect dialect) : base(transactionFactory, asyncTransactionFactory, dialect) { }
  }
  
  public class SupplierRepository : RepositoryBase<Supplier>, ISupplierRepository
  {
    public SupplierRepository(IDbTransaction transaction) : base(transaction) { }

    internal SupplierRepository(
      Func<IDbTransaction> transactionFactory,
      Func<CancellationToken, Task<IDbTransaction>> asyncTransactionFactory,
      ISqlDialect dialect) : base(transactionFactory, asyncTransactionFactory, dialect) { }
  }
  
  public class TerritoryRepository : RepositoryBase<Territory>, ITerritoryRepository
  {
    public TerritoryRepository(IDbTransaction transaction) : base(transaction) { }

    internal TerritoryRepository(
      Func<IDbTransaction> transactionFactory,
      Func<CancellationToken, Task<IDbTransaction>> asyncTransactionFactory,
      ISqlDialect dialect) : base(transactionFactory, asyncTransactionFactory, dialect) { }
  }
  
}