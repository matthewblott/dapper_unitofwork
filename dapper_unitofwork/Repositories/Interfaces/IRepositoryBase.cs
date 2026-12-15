namespace dapper_unitofwork.Repositories.Interfaces;

using System;
using System.Collections.Generic;
using System.Data;

public interface IRepositoryBase<T> where T : class
{
  IEnumerable<T> All();
  T Find(object id);
  object Add(T entity);
  void Update(T entity);
  void Remove(object id);
  IEnumerable<TResult> Query<TResult>(string sql, Func<IDataRecord, TResult> map, Action<IDbCommand>? bind = null);
  PagedResult<T> Page(int pageNumber, int pageSize, string? orderBy = null, bool descending = false);
  TResult? Scalar<TResult>(string sql, Action<IDbCommand>? bind = null);
}
