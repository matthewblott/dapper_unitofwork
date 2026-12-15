namespace dapper_unitofwork.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class CustomerRepository(IDbTransaction transaction) :
  RepositoryBase<Customer>(transaction), ICustomerRepository
{
<<<<<<< HEAD
||||||| 4237ee7
=======
  public IEnumerable<CustomerSummary> GetSummaries(string country) =>
    Query(
      """
        select
          c.CustomerId,
          c.CompanyName,
          count(o.OrderId)
        from
          Customers c
        left join
          Orders o on o.CustomerId = c.CustomerId
        where
          c.Country = @country
        group by
          c.CustomerId, c.CompanyName
        """,
      r => new CustomerSummary
      {
        CustomerId = r.GetString(0),
        CompanyName = r.GetString(1),
        OrderCount = r.GetInt64(2),
      },
      cmd => cmd.AddParam("@country", country));

  public IEnumerable<Customer> GetByCountry(string country) =>
    Query(
      $"select {string.Join(",", Customer.Columns)} from {Customer.TableName} where Country = @country",
      Customer.Read,
      cmd => cmd.AddParam("@country", country));

>>>>>>> aot-generator
}
