namespace dapper_unitofwork.Entities
{
  using System.ComponentModel.DataAnnotations;
  using System.ComponentModel.DataAnnotations.Schema;

  [Table("Shippers")]
  public class Shipper
  {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ShipperId { get; set; }
    public string CompanyName { get; set; }
    public string Phone { get; set; }
  }
}