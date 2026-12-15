namespace dapper_unitofwork;

public readonly record struct Pager(int Page, int PageSize, int TotalCount)
{
  public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
  public int Offset => (Page - 1) * PageSize;
  public int? Prev => Page > 1 ? Page - 1 : null;
  public int? Next => Page < TotalPages ? Page + 1 : null;

  public static Pager Create(int? page, int? pageSize, int totalCount)
  {
    var size = Math.Clamp(pageSize ?? 25, 1, 100);
    var pages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)size));
    return new(Math.Clamp(page ?? 1, 1, pages), size, totalCount);
  }
}

public sealed record PagedResult<TItem>(
  IReadOnlyList<TItem> Items, int PageNumber, int PageSize, long TotalCount)
{
  public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
