namespace dapper_unitofwork;

public sealed record PagedResult<TItem>(
  IReadOnlyList<TItem> Items, int PageNumber, int PageSize, long TotalCount)
{
  public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
