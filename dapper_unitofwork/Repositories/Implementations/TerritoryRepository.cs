namespace dapper_unitofwork.Repositories.Implementations;

using System.Data.Common;
using Entities;
using Interfaces;

public class TerritoryRepository(DbTransaction transaction) :
  RepositoryBase<Territory>(transaction), ITerritoryRepository
{
}
