namespace dapper_unitofwork.Repositories.Implementations;

using dapper_unitofwork.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

public abstract class RepositoryBase<T>(IDbTransaction transaction) where T : class, IEntity<T>
{
  protected IDbTransaction Transaction { get; } = transaction;
  protected IDbConnection Connection => Transaction.Connection;

  private static readonly string SelectSql =
    $"select {string.Join(",", T.Columns)} from {T.TableName}";

  private static readonly string InsertSql =
    $"insert into {T.TableName} ({string.Join(",", T.InsertColumns)}) " +
    $"values ({string.Join(",", T.InsertColumns.Select(c => "@" + c))}); select last_insert_rowid();";

  private static readonly string UpdateSql =
    $"update {T.TableName} set {string.Join(",", T.UpdateColumns.Select(c => $"{c}=@{c}"))} " +
    $"where {T.IdColumn}=@id";

    private IDbCommand Cmd(string sql)
  {
    var cmd = Connection.CreateCommand();
    cmd.Transaction = Transaction;
    cmd.CommandText = sql;
    return cmd;
  }

  public IEnumerable<T> All()
  {
    using var cmd = Cmd(SelectSql);
    using var r = cmd.ExecuteReader();
    var list = new List<T>();
    while (r.Read()) list.Add(T.Read(r));
    return list;
  }

  public T? Find(object id)
  {
    using var cmd = Cmd($"{SelectSql} where {T.IdColumn}=@id");
    cmd.AddParam("@id", id);
    using var r = cmd.ExecuteReader();
    return r.Read() ? T.Read(r) : null;
  }

  public object Add(T entity)
  {
    using var cmd = Cmd(InsertSql);
    T.Bind(cmd, entity);
    var rowId = Convert.ToInt64(cmd.ExecuteScalar());
    return T.HasIdentity ? rowId : entity.IdValue;
  }

  public void Update(T entity)
  {
    using var cmd = Cmd(UpdateSql);
    T.Bind(cmd, entity);
    cmd.AddParam("@id", entity.IdValue);
    cmd.ExecuteNonQuery();
  }

  public void Remove(object id)
  {
    using var cmd = Cmd($"delete from {T.TableName} where {T.IdColumn}=@id");
    cmd.AddParam("@id", id);
    cmd.ExecuteNonQuery();
  }

  public IEnumerable<TResult> Query<TResult>(
    string sql, Func<IDataRecord, TResult> map, Action<IDbCommand>? bind = null)
  {
    using var cmd = Cmd(sql);
    bind?.Invoke(cmd);
    using var r = cmd.ExecuteReader();
    var list = new List<TResult>();
    while (r.Read()) list.Add(map(r));
    return list;
  }

}

internal static class DbCommandExtensions
{
  public static void AddParam(this IDbCommand cmd, string name, object? value)
  {
    var p = cmd.CreateParameter();
    p.ParameterName = name;
    p.Value = value ?? DBNull.Value;
    cmd.Parameters.Add(p);
  }
}
