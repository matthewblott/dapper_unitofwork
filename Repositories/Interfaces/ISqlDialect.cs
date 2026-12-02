namespace dapper_unitofwork.Repositories.Interfaces
{
  using System;

  public interface ISqlDialect
  {
    string QuoteIdentifier(string identifier);
    string SelectColumn(string columnName, string propertyName, Type propertyType);
    string AppendIdentityQuery(string insertSql, string keyColumn);
  }
}