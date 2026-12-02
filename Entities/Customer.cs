namespace dapper_unitofwork.Entities
{
  using System.ComponentModel.DataAnnotations;
  using System.ComponentModel.DataAnnotations.Schema;
  using System.Collections.Generic;

  [Table("Customers")]
  public class Customer
  {
    public ICollection<Order> Orders { get; private set; }
    public Customer() => Orders = new HashSet<Order>();

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string CustomerId { get; set; }
    public string CompanyName { get; set; }
    public string ContactName { get; set; }
    public string ContactTitle { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string Region { get; set; }
    public string PostalCode { get; set; }
    public string Country { get; set; }
    public string Phone { get; set; }
    public string Fax { get; set; }
    
  }  
}