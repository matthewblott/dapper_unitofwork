namespace dapper_unitofwork;

<<<<<<< HEAD
using dapper_unitofwork.Repositories.Interfaces;
||||||| 4237ee7
=======
using Repositories.Interfaces;
>>>>>>> aot-generator

public interface IUnitOfWork : IDisposable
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
}
