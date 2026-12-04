namespace dapper_unitofwork.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class RegionRepository(IDbTransaction transaction) :
  RepositoryBase<Region>(transaction), IRegionRepository
{
}
