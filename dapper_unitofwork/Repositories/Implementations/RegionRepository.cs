namespace dapper_unitofwork.Repositories.Implementations;

using System.Data.Common;
using Entities;
using Interfaces;

public class RegionRepository(DbTransaction transaction) :
  RepositoryBase<Region>(transaction), IRegionRepository
{
}
