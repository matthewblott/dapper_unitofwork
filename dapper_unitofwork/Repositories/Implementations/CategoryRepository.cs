namespace dapper_unitofwork.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class CategoryRepository(IDbTransaction transaction) :
  RepositoryBase<Category>(transaction), ICategoryRepository
{
}
