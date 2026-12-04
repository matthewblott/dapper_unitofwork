namespace dapper_unitofwork.Repositories.Implementations;

using System.Data.Common;
using Entities;
using Interfaces;

public class ProductRepository(DbTransaction transaction) :
  RepositoryBase<Product>(transaction), IProductRepository
{
}
