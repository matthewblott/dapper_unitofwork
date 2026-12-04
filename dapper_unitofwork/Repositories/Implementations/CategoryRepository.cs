namespace dapper_unitofwork.Repositories.Implementations;

using System.Data.Common;
using Entities;
using Interfaces;

public class CategoryRepository(DbTransaction transaction) :
  RepositoryBase<Category>(transaction), ICategoryRepository
{
}
