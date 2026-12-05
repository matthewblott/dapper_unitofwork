namespace dapper_unitofwork.Entities;

public partial class Shipper
{
  public int ShipperId { get; set; }
  public string CompanyName { get; set; } = string.Empty;
}
