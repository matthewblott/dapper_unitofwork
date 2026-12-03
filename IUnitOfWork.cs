namespace dapper_unitofwork
{
  using System;
  using System.Threading;
  using System.Threading.Tasks;
  using Repositories.Interfaces;

  public interface IUnitOfWork : IDisposable, IAsyncDisposable
  {
    ICategoryRepository CategoryRepository { get; }
    ICustomerRepository CustomerRepository { get; }
    IEmployeeRepository EmployeeRepository { get; }
    IOrderRepository OrderRepository { get; }
    IProductRepository ProductRepository { get; }
    IRegionRepository RegionRepository { get; }
    IShipperRepository ShipperRepository { get; }
    ISupplierRepository SupplierRepository { get; }
    ITerritoryRepository TerritoryRepository { get; }
    
    void Commit();
    Task CommitAsync(CancellationToken cancellationToken = default);
  }
}
