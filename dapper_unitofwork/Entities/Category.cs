namespace dapper_unitofwork.Entities;

using System.Collections.Generic;

public partial class Category
{
  public Category()
  {
    Products = new HashSet<Product>();
  }

  public ICollection<Product> Products { get; private set; }

  public int CategoryId { get; set; }
  public string CategoryName { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
}
