namespace dapper_unitofwork.Repositories.Interfaces;

using Entities;

public interface ICustomerRepository : IRepositoryBase<Customer>
{
<<<<<<< HEAD
  
||||||| 4237ee7
=======
  IEnumerable<CustomerSummary> GetSummaries(string country); 
  IEnumerable<Customer> GetByCountry(string country);
>>>>>>> aot-generator
}
