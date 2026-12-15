namespace dapper_unitofwork.Entities;

<<<<<<< HEAD
||||||| 4237ee7
=======
[Entity]
>>>>>>> aot-generator
public partial class OrderDetail
{
  public Order Order { get; set; }
  public Product Product { get; set; }
  public int OrderId { get; set; }
  public int ProductId { get; set; }
  public decimal UnitPrice { get; set; }
  public short Quantity { get; set; }
  public float Discount { get; set; }   
}
