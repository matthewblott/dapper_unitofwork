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

  Task<IReadOnlyList<T>> AllAsync(CancellationToken token = default);
  Task<T?> FindAsync(object id, CancellationToken token = default);
  Task<object> AddAsync(T? entity, CancellationToken token = default);
  Task UpdateAsync(T? entity, CancellationToken token = default);
  Task RemoveAsync(object id, CancellationToken token = default);
}
