namespace dapper_unitofwork.Repositories.Implementations;

using System.Data.Common;
using Entities;
using Interfaces;

public class EmployeeRepository(DbTransaction transaction) :
  RepositoryBase<Employee>(transaction), IEmployeeRepository
{
}
