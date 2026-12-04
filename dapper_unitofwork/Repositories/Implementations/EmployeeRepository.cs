namespace dapper_unitofwork.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class EmployeeRepository(IDbTransaction transaction) :
  RepositoryBase<Employee>(transaction), IEmployeeRepository
{
}
