namespace dapper_unitofwork.Repositories.Implementations
{
  using System;
  using Interfaces;

  public sealed class SqliteDialect : ISqlDialect
  {
    public string QuoteIdentifier(string identifier) => $"\"{identifier.Replace("\"", "\"\"")}\"";

    public string SelectColumn(string columnName, string propertyName, Type propertyType)
    {
      var column = QuoteIdentifier(columnName);
      var alias = QuoteIdentifier(propertyName);
      var valueType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
      return valueType == typeof(bool)
        ? $"case when {column} is null then null when lower(cast({column} as text)) in ('1', 'true') then 1 else 0 end as {alias}"
        : columnName == propertyName ? column : $"{column} as {alias}";
    }

    public string AppendIdentityQuery(string insertSql, string keyColumn) =>
      $"{insertSql}; select last_insert_rowid();";
  }
}