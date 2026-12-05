namespace dapper_unitofwork.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class CustomerRepository(IDbTransaction transaction) :
  RepositoryBase<Customer>(transaction), ICustomerRepository
{
}
