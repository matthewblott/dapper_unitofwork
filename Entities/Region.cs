namespace dapper_unitofwork.Entities
{
  using System.ComponentModel.DataAnnotations;
  using System.ComponentModel.DataAnnotations.Schema;
  using System.Collections.Generic;

  [Table("Regions")]
  public class Region
  {
    public Region()
    {
      Territories = new HashSet<Territory>();
    }

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("RegionID")]
    public int RegionId { get; set; }
    public string RegionDescription { get; set; }

    public ICollection<Territory> Territories { get; private set; }
  }
}