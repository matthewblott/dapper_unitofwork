namespace dapper_unitofwork.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class SupplierRepository(IDbTransaction transaction) :
  RepositoryBase<Supplier>(transaction), ISupplierRepository
{
}
