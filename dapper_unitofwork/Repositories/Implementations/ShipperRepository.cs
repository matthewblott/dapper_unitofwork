namespace dapper_unitofwork.Repositories.Implementations;

using System.Data.Common;
using Entities;
using Interfaces;

public class ShipperRepository(DbTransaction transaction) :
  RepositoryBase<Shipper>(transaction), IShipperRepository
{
}
