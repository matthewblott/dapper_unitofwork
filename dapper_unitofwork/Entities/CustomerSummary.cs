namespace dapper_unitofwork.Entities;

[Entity]
public partial class CustomerSummary
{
  public string CustomerId { get; set; } = string.Empty;
  public string CompanyName { get; set; } = string.Empty;
  public long OrderCount { get; set; }
}

