namespace dapper_unitofwork.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class OrderRepository(IDbTransaction transaction) :
  RepositoryBase<Order>(transaction), IOrderRepository
{

}
