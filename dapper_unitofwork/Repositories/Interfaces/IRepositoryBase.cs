namespace dapper_unitofwork.Repositories.Interfaces;

<<<<<<< HEAD
using System.Collections.Generic;

public interface IRepositoryBase<T> where T : class
{
  IEnumerable<T> All();
  T Find(object id);
  object Add(T entity);
  void Update(T entity);
  void Remove(object id);
||||||| 4237ee7
=======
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
>>>>>>> aot-generator
}
