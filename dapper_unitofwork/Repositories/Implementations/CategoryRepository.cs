namespace dapper_unitofwork.Repositories.Implementations;

<<<<<<< HEAD
using Entities;
using Interfaces;
using System.Data;
||||||| 4237ee7
=======
using System.Data;
using Entities;
using Interfaces;
>>>>>>> aot-generator

public class CategoryRepository(IDbTransaction transaction) :
  RepositoryBase<Category>(transaction), ICategoryRepository
{
}
