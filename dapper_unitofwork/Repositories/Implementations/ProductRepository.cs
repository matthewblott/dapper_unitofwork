namespace dapper_unitofwork.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class ProductRepository(IDbTransaction transaction) :
  RepositoryBase<Product>(transaction), IProductRepository
{
}
