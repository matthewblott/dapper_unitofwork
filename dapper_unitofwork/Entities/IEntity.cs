namespace dapper_unitofwork.Entities;

using System.Data;

public interface IEntity<T> where T : class, IEntity<T>
{
  static abstract string TableName { get; }
  static abstract string IdColumn { get; }
  static abstract bool HasIdentity { get; }
  static abstract string[] Columns { get; }        // all columns, in Read() order
  static abstract string[] InsertColumns { get; }  // excludes id if identity
  static abstract string[] UpdateColumns { get; }  // excludes id
  static abstract void Bind(IDbCommand cmd, T e);  // adds @params for Insert/UpdateColumns
  static abstract T Read(IDataRecord r);
  object IdValue { get; }
}
