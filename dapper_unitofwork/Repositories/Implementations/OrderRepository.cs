namespace dapper_unitofwork.Repositories.Implementations;

using System.Data.Common;
using Entities;
using Interfaces;

public class OrderRepository(DbTransaction transaction) :
  RepositoryBase<Order>(transaction), IOrderRepository
{

}
