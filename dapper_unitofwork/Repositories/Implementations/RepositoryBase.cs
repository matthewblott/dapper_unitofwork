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

  public TResult? Scalar<TResult>(string sql, Action<IDbCommand>? bind = null)
  {
    using var cmd = Cmd(sql);
    bind?.Invoke(cmd);
    var value = cmd.ExecuteScalar();
    return value is null or DBNull
        ? default
        : (TResult)Convert.ChangeType(value, typeof(TResult));
  }

  public PagedResult<T> Page(
    int pageNumber, int pageSize, string? orderBy = null, bool descending = false)
  {
    ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(pageNumber, 0, nameof(pageNumber));
    ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(pageSize, 0, nameof(pageSize));

    // Only ever order by a known column. Match against T.Columns and use the
    // canonical name, so user input never reaches the SQL text.
    var column = orderBy is null
      ? T.IdColumn
      : T.Columns.FirstOrDefault(c => string.Equals(c, orderBy, StringComparison.OrdinalIgnoreCase))
        ?? throw new ArgumentException($"Unknown column '{orderBy}'.", nameof(orderBy));

    var direction = descending ? "desc" : "asc";

    var items = Query(
      $"{SelectSql} order by {column} {direction} limit @take offset @skip",
      T.Read,
      cmd =>
      {
        cmd.AddParam("@take", pageSize);
        cmd.AddParam("@skip", (pageNumber - 1) * pageSize);
      });

    var total = Scalar<long>($"select count(*) from {T.TableName}");

    return new PagedResult<T>(items.ToList(), pageNumber, pageSize, total);
  }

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
