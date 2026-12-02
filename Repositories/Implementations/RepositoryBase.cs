namespace dapper_unitofwork.Repositories.Implementations
{
  using System;
  using System.Collections.Generic;
  using System.ComponentModel.DataAnnotations;
  using System.ComponentModel.DataAnnotations.Schema;
  using System.Data;
  using System.Linq;
  using System.Reflection;
  using System.Threading;
  using System.Threading.Tasks;
  using Dapper;
  using Interfaces;

  public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
  {
    private readonly Func<IDbTransaction> _transactionFactory;
    private readonly Func<CancellationToken, Task<IDbTransaction>> _asyncTransactionFactory;
    private readonly ISqlDialect _dialect;
    private static readonly EntityMapping Mapping = EntityMapping.Create(typeof(T));

    protected RepositoryBase(IDbTransaction transaction) : this(transaction, new SqliteDialect()) { }

    protected RepositoryBase(IDbTransaction transaction, ISqlDialect dialect)
      : this(() => transaction, _ => Task.FromResult(transaction), dialect) { }

    protected RepositoryBase(
      Func<IDbTransaction> transactionFactory,
      Func<CancellationToken, Task<IDbTransaction>> asyncTransactionFactory,
      ISqlDialect dialect)
    {
      _transactionFactory = transactionFactory ?? throw new ArgumentNullException(nameof(transactionFactory));
      _asyncTransactionFactory = asyncTransactionFactory ?? throw new ArgumentNullException(nameof(asyncTransactionFactory));
      _dialect = dialect ?? throw new ArgumentNullException(nameof(dialect));
    }

    public IEnumerable<T> All()
    {
      var transaction = GetTransaction();
      return transaction.Connection.Query<T>(CreateSelectSql(), transaction: transaction);
    }

    public T Find(object id)
    {
      var transaction = GetTransaction();
      return transaction.Connection.QueryFirstOrDefault<T>(CreateSelectSql($" where {_dialect.QuoteIdentifier(GetColumnName(Mapping.KeyProperty))} = @id"),
        new { id }, transaction);
    }

    public object Add(T entity)
    {
      if (entity == null)
      {
        throw new ArgumentNullException(nameof(entity));
      }

      var properties = GetScalarProperties();
      var insertProperties = Mapping.IsIdentity
        ? properties.Where(p => p != Mapping.KeyProperty).ToList()
        : properties;
      var parameters = GetParams(properties, entity);
      var insertSql = CreateInsertSql(insertProperties);
      var transaction = GetTransaction();

      if (!Mapping.IsIdentity)
      {
        transaction.Connection.Execute(insertSql, parameters, transaction);
        return Mapping.KeyProperty.GetValue(entity);
      }

      var sql = _dialect.AppendIdentityQuery(insertSql, _dialect.QuoteIdentifier(GetColumnName(Mapping.KeyProperty)));
      var rowId = transaction.Connection.QuerySingle<long>(sql, parameters, transaction);
      return ConvertIdentity(rowId);
    }

    public void Update(T entity)
    {
      if (entity == null)
      {
        throw new ArgumentNullException(nameof(entity));
      }

      var properties = GetScalarProperties().Where(p => p != Mapping.KeyProperty).ToList();
      if (properties.Count == 0)
      {
        throw new InvalidOperationException($"'{typeof(T).Name}' has no writable scalar properties to update.");
      }

      var parameters = GetParams(properties, entity);
      parameters.Add("id", Mapping.KeyProperty.GetValue(entity));
      var transaction = GetTransaction();
      transaction.Connection.Execute(CreateUpdateSql(properties), parameters, transaction);
    }

    public void Remove(object id)
    {
      var transaction = GetTransaction();
      transaction.Connection.Execute(
        $"delete from {_dialect.QuoteIdentifier(Mapping.TableName)} where {_dialect.QuoteIdentifier(GetColumnName(Mapping.KeyProperty))} = @id",
        new { id }, transaction);
    }

    public async Task<IEnumerable<T>> AllAsync(CancellationToken cancellationToken = default)
    {
      var transaction = await GetTransactionAsync(cancellationToken).ConfigureAwait(false);
      return await transaction.Connection.QueryAsync<T>(new CommandDefinition(
        CreateSelectSql(), transaction: transaction, cancellationToken: cancellationToken)).ConfigureAwait(false);
    }

    public async Task<T> FindAsync(object id, CancellationToken cancellationToken = default)
    {
      var transaction = await GetTransactionAsync(cancellationToken).ConfigureAwait(false);
      return await transaction.Connection.QueryFirstOrDefaultAsync<T>(new CommandDefinition(
        CreateSelectSql($" where {_dialect.QuoteIdentifier(GetColumnName(Mapping.KeyProperty))} = @id"),
        new { id }, transaction, cancellationToken: cancellationToken)).ConfigureAwait(false);
    }

    public async Task<object> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
      if (entity == null)
      {
        throw new ArgumentNullException(nameof(entity));
      }

      var properties = GetScalarProperties();
      var insertProperties = Mapping.IsIdentity
        ? properties.Where(p => p != Mapping.KeyProperty).ToList()
        : properties;
      var parameters = GetParams(properties, entity);
      var transaction = await GetTransactionAsync(cancellationToken).ConfigureAwait(false);
      var insertSql = CreateInsertSql(insertProperties);

      if (!Mapping.IsIdentity)
      {
        await transaction.Connection.ExecuteAsync(new CommandDefinition(
          insertSql, parameters, transaction, cancellationToken: cancellationToken)).ConfigureAwait(false);
        return Mapping.KeyProperty.GetValue(entity);
      }

      var sql = _dialect.AppendIdentityQuery(insertSql, _dialect.QuoteIdentifier(GetColumnName(Mapping.KeyProperty)));
      var rowId = await transaction.Connection.QuerySingleAsync<long>(new CommandDefinition(
        sql, parameters, transaction, cancellationToken: cancellationToken)).ConfigureAwait(false);
      return ConvertIdentity(rowId);
    }

    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
      if (entity == null)
      {
        throw new ArgumentNullException(nameof(entity));
      }

      var properties = GetScalarProperties().Where(p => p != Mapping.KeyProperty).ToList();
      if (properties.Count == 0)
      {
        throw new InvalidOperationException($"'{typeof(T).Name}' has no writable scalar properties to update.");
      }

      var parameters = GetParams(properties, entity);
      parameters.Add("id", Mapping.KeyProperty.GetValue(entity));
      var transaction = await GetTransactionAsync(cancellationToken).ConfigureAwait(false);
      await transaction.Connection.ExecuteAsync(new CommandDefinition(
        CreateUpdateSql(properties), parameters, transaction, cancellationToken: cancellationToken)).ConfigureAwait(false);
    }

    public async Task RemoveAsync(object id, CancellationToken cancellationToken = default)
    {
      var transaction = await GetTransactionAsync(cancellationToken).ConfigureAwait(false);
      await transaction.Connection.ExecuteAsync(new CommandDefinition(
        $"delete from {_dialect.QuoteIdentifier(Mapping.TableName)} where {_dialect.QuoteIdentifier(GetColumnName(Mapping.KeyProperty))} = @id",
        new { id }, transaction, cancellationToken: cancellationToken)).ConfigureAwait(false);
    }

    private IDbTransaction GetTransaction() =>
      _transactionFactory() ?? throw new InvalidOperationException("The unit of work has no active transaction.");

    private async Task<IDbTransaction> GetTransactionAsync(CancellationToken cancellationToken) =>
      await _asyncTransactionFactory(cancellationToken).ConfigureAwait(false) ??
      throw new InvalidOperationException("The unit of work has no active transaction.");

    private string CreateSelectSql(string suffix = null) =>
      $"select {string.Join(", ", GetScalarProperties().Select(p => _dialect.SelectColumn(GetColumnName(p), p.Name, p.PropertyType)))} " +
      $"from {_dialect.QuoteIdentifier(Mapping.TableName)}{suffix}";

    private string CreateInsertSql(IEnumerable<PropertyInfo> properties)
    {
      var propertyList = properties.ToList();
      if (propertyList.Count == 0)
      {
        return $"insert into {_dialect.QuoteIdentifier(Mapping.TableName)} default values";
      }

      var columns = string.Join(", ", propertyList.Select(p => _dialect.QuoteIdentifier(GetColumnName(p))));
      var values = string.Join(", ", propertyList.Select(p => "@" + p.Name));
      return $"insert into {_dialect.QuoteIdentifier(Mapping.TableName)} ({columns}) values ({values})";
    }

    private string CreateUpdateSql(IEnumerable<PropertyInfo> properties)
    {
      var assignments = string.Join(", ", properties.Select(p =>
        $"{_dialect.QuoteIdentifier(GetColumnName(p))} = @{p.Name}"));
      return $"update {_dialect.QuoteIdentifier(Mapping.TableName)} set {assignments} where " +
        $"{_dialect.QuoteIdentifier(GetColumnName(Mapping.KeyProperty))} = @id";
    }

    private static string GetColumnName(PropertyInfo property) =>
      property.GetCustomAttribute<ColumnAttribute>()?.Name ?? property.Name;

    private static List<PropertyInfo> GetScalarProperties() => typeof(T).GetProperties()
      .Where(p => p.GetIndexParameters().Length == 0 && p.GetMethod?.IsPublic == true && p.SetMethod?.IsPublic == true)
      .Where(p => IsScalar(p.PropertyType))
      .ToList();

    private static bool IsScalar(Type propertyType)
    {
      var type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
      return type.IsEnum ||
        (type.IsPrimitive && type != typeof(char) && type != typeof(IntPtr) && type != typeof(UIntPtr)) ||
        type == typeof(string) ||
        type == typeof(decimal) ||
        type == typeof(DateTime) ||
        type == typeof(DateTimeOffset) ||
        type == typeof(DateOnly) ||
        type == typeof(TimeOnly) ||
        type == typeof(TimeSpan) ||
        type == typeof(Guid) ||
        type == typeof(byte[]);
    }

    private static DynamicParameters GetParams(IEnumerable<PropertyInfo> properties, object entity)
    {
      var parameters = new DynamicParameters();
      foreach (var property in properties)
      {
        parameters.Add(property.Name, property.GetValue(entity));
      }

      return parameters;
    }

    private object ConvertIdentity(long value)
    {
      var keyType = Nullable.GetUnderlyingType(Mapping.KeyProperty.PropertyType) ?? Mapping.KeyProperty.PropertyType;
      try
      {
        return Convert.ChangeType(value, keyType);
      }
      catch (OverflowException)
      {
        return value;
      }
    }

    private sealed class EntityMapping
    {
      private EntityMapping(string tableName, PropertyInfo keyProperty, bool isIdentity)
      {
        TableName = tableName;
        KeyProperty = keyProperty;
        IsIdentity = isIdentity;
      }

      public string TableName { get; }
      public PropertyInfo KeyProperty { get; }
      public bool IsIdentity { get; }

      public static EntityMapping Create(Type entityType)
      {
        var table = entityType.GetCustomAttribute<TableAttribute>();
        var keyProperties = entityType.GetProperties()
          .Where(p => p.GetCustomAttribute<KeyAttribute>() != null)
          .ToList();
        if (table == null || string.IsNullOrWhiteSpace(table.Name))
        {
          throw new InvalidOperationException($"'{entityType.Name}' must declare a table name with TableAttribute.");
        }

        if (keyProperties.Count != 1)
        {
          throw new InvalidOperationException($"'{entityType.Name}' must declare exactly one key with KeyAttribute.");
        }

        var generated = keyProperties[0].GetCustomAttribute<DatabaseGeneratedAttribute>();
        return new EntityMapping(table.Name, keyProperties[0], generated?.DatabaseGeneratedOption == DatabaseGeneratedOption.Identity);
      }
    }

  }
  
}