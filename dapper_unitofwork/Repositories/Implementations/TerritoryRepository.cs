namespace dapper_unitofwork.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class TerritoryRepository(IDbTransaction transaction) :
  RepositoryBase<Territory>(transaction), ITerritoryRepository
{
}
