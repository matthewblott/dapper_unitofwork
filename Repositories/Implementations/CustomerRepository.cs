namespace dapper_unitofwork.Repositories.Implementations
{
  using System;
  using System.Data;
  using System.Threading;
  using System.Threading.Tasks;
  using Entities;
  using Interfaces;

  public class CustomerRepository : RepositoryBase<Customer>, ICustomerRepository
  {
    public CustomerRepository(IDbTransaction transaction) : base(transaction) { }

    internal CustomerRepository(
      Func<IDbTransaction> transactionFactory,
      Func<CancellationToken, Task<IDbTransaction>> asyncTransactionFactory,
      ISqlDialect dialect) : base(transactionFactory, asyncTransactionFactory, dialect) { }
  }
  
}