namespace dapper_unitofwork.Repositories.Interfaces;

using Entities;

public interface ICustomerRepository : IRepositoryBase<Customer>
{
  IEnumerable<CustomerSummary> GetSummaries(string country); 
  IEnumerable<Customer> GetByCountry(string country);
}
