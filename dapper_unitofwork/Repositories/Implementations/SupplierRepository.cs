namespace dapper_unitofwork.Repositories.Implementations;

using System.Data.Common;
using Entities;
using Interfaces;

public class SupplierRepository(DbTransaction transaction) :
  RepositoryBase<Supplier>(transaction), ISupplierRepository
{
}
