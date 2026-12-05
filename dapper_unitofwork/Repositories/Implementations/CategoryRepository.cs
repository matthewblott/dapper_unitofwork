namespace dapper_unitofwork.Repositories.Implementations;

using Entities;
using Interfaces;
using System.Data;

public class CategoryRepository(IDbTransaction transaction) :
  RepositoryBase<Category>(transaction), ICategoryRepository
{
}
