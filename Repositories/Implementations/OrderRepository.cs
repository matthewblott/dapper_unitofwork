namespace dapper_unitofwork.Repositories.Implementations
{
  using System;
  using System.Data;
  using System.Threading;
  using System.Threading.Tasks;
  using Entities;
  using Interfaces;

  public class OrderRepository : RepositoryBase<Order>, IOrderRepository
  {
    public OrderRepository(IDbTransaction transaction) : base(transaction) { }

    internal OrderRepository(
      Func<IDbTransaction> transactionFactory,
      Func<CancellationToken, Task<IDbTransaction>> asyncTransactionFactory,
      ISqlDialect dialect) : base(transactionFactory, asyncTransactionFactory, dialect) { }
  }
}