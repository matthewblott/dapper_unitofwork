namespace dapper_unitofwork.Repositories.Interfaces
{
  using System.Collections.Generic;
  using System.Threading;
  using System.Threading.Tasks;

  public interface IRepositoryBase<T> where T : class
  {
    IEnumerable<T> All();
    T Find(object id);
    object Add(T entity);
    void Update(T entity);
    void Remove(object id);
    Task<IEnumerable<T>> AllAsync(CancellationToken cancellationToken = default);
    Task<T> FindAsync(object id, CancellationToken cancellationToken = default);
    Task<object> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task RemoveAsync(object id, CancellationToken cancellationToken = default);
  }
}