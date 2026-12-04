namespace dapper_unitofwork.Entities;

using System.Collections.Generic;
using System.Data;
using Repositories.Implementations;
using Humanizer;

public sealed class Category : IEntity<Category>
{
  public Category()
  {
    Products = new HashSet<Product>();
  }

  public ICollection<Product> Products { get; private set; }

  public long CategoryId { get; set; }
  public string CategoryName { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;

  public static string TableName => nameof(Category).Pluralize();
  public static string IdColumn => nameof(CategoryId);
  public static bool HasIdentity => true;
  public static string[] Columns => [nameof(CategoryId), nameof(CategoryName), nameof(Description)];
  public static string[] InsertColumns => [nameof(CategoryName), nameof(Description)];
  public static string[] UpdateColumns => [nameof(CategoryName), nameof(Description)];
  public object IdValue => CategoryId;

  public static void Bind(IDbCommand cmd, Category e) {
    cmd.AddParam($"@{nameof(CategoryName)}", e.CategoryName);
    cmd.AddParam($"@{nameof(Description)}", e.Description);
  } 

  public static Category Read(IDataRecord r) =>
    new() 
    {
      CategoryId = r.GetInt64(0),
      CategoryName = r.GetString(1),
      Description = r.GetString(2)
    };
}
