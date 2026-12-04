namespace dapper_unitofwork;

using Dapper;
using System.Data.SQLite;

public static class Utilities
{
  public static void Reset(string connectionString)
  {
    const string sql = "update sqlite_sequence set seq = 8 where name = 'Categories';";
    using var connection = new SQLiteConnection(connectionString);
    connection.Execute(sql);
  }
}
