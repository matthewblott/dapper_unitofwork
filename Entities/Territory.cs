namespace dapper_unitofwork.Entities
{
  using System.ComponentModel.DataAnnotations;
  using System.ComponentModel.DataAnnotations.Schema;
  using System.Collections.Generic;

  [Table("Territories")]
  public class Territory
  {
    public Territory()
    {
      EmployeeTerritories = new HashSet<EmployeeTerritory>();
    }

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string TerritoryId { get; set; }
    public string TerritoryDescription { get; set; }
    public int RegionId { get; set; }

    public Region Region { get; set; }
    public ICollection<EmployeeTerritory> EmployeeTerritories { get; private set; }
  }
}