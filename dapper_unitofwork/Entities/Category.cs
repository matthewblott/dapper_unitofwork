namespace dapper_unitofwork.Entities;

using System.Collections.Generic;

<<<<<<< HEAD
public partial class Category
{
  public Category()
  {
    Products = new HashSet<Product>();
  }

  public ICollection<Product> Products { get; private set; }

  public int CategoryId { get; set; }
||||||| 4237ee7
=======
[Entity]
public partial class Category
{
  public Category()
  {
    Products = new HashSet<Product>();
  }

  public ICollection<Product> Products { get; private set; }

  public long CategoryId { get; set; }
>>>>>>> aot-generator
  public string CategoryName { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
}
