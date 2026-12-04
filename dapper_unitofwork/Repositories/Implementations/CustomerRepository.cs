namespace dapper_unitofwork.Repositories.Implementations;

using System.Data.Common;
using Entities;
using Interfaces;

public class CustomerRepository(DbTransaction transaction) :
  RepositoryBase<Customer>(transaction), ICustomerRepository
{
}
