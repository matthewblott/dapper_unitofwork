namespace dapper_unitofwork.Entities;

using System.Collections.Generic;

<<<<<<< HEAD
||||||| 4237ee7
=======
[Entity]
>>>>>>> aot-generator
public partial class Region
{
  public Region()
  {
    Territories = new HashSet<Territory>();
  }

  public int RegionId { get; set; }
  public string RegionDescription { get; set; }

  public ICollection<Territory> Territories { get; private set; }
}
