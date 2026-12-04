using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace generators;

[Generator]
public sealed class EntityGenerator : IIncrementalGenerator
{
  private const string AttributeSource = """
    namespace generators;
    [System.AttributeUsage(System.AttributeTargets.Class)]
    internal sealed class EntityAttribute : System.Attribute { }
    """;

  public void Initialize(IncrementalGeneratorInitializationContext ctx)
  {
    ctx.RegisterPostInitializationOutput(c =>
      c.AddSource("generators.EntityAttribute.g.cs", AttributeSource));

    var entities = ctx.SyntaxProvider.ForAttributeWithMetadataName(
      "generators.EntityAttribute",
      predicate: (node, _) => node is ClassDeclarationSyntax,
      transform: (gc, _) => (INamedTypeSymbol)gc.TargetSymbol);

    ctx.RegisterSourceOutput(entities, (spc, type) =>
    {
      var source = Emit(type, spc);
      if (source is not null)
        spc.AddSource($"{type.Name}.g.cs", source);
    });
  }

  private static string? Emit(INamedTypeSymbol type, SourceProductionContext spc)
  {
    var name = type.Name;
    var idName = name + "Id";

    var props = type.GetMembers().OfType<IPropertySymbol>()
      .Where(IsMapped)
      .ToList();

    var id = props.FirstOrDefault(p => p.Name == idName);
    if (id is null)
      return null; // report a Diagnostic here

    var ordered = new[] { id }.Concat(props.Where(p => p.Name != idName)).ToList();
    var nonId = ordered.Skip(1).ToList();
    var identity = id.Type.SpecialType != SpecialType.System_String;
    var insert = identity ? nonId : ordered;

    static string Names(IEnumerable<IPropertySymbol> ps) =>
      string.Join(", ", ps.Select(p => $"nameof({p.Name})"));

    var bindLines = string.Join("\n        ", insert.Select(p =>
      $"cmd.AddParam(\"@\" + nameof({p.Name}), {BindExpr(p)});"));

    var readLines = string.Join("\n        ", ordered.Select((p, i) =>
      $"{p.Name} = {ReadExpr(p, i)},"));

    return $$"""
      using Humanizer;
      using generators;
      using dapper_unitofwork.Entities;
      using dapper_unitofwork.Repositories.Implementations;

      namespace {{type.ContainingNamespace.ToDisplayString()}};

      partial class {{name}} : IEntity<{{name}}>
      {
        public static string TableName { get; } = nameof({{name}}).Pluralize();
        public static string IdColumn => nameof({{idName}});
        public static bool HasIdentity => {{(identity ? "true" : "false")}};
        public static string[] Columns { get; } = [{{Names(ordered)}}];
        public static string[] InsertColumns { get; } = [{{Names(insert)}}];
        public static string[] UpdateColumns { get; } = [{{Names(nonId)}}];
        public object IdValue => {{idName}};

        public static void Bind(System.Data.IDbCommand cmd, {{name}} e)
        {
          {{bindLines}}
        }

        public static {{name}} Read(System.Data.IDataRecord r) => new()
        {
          {{readLines}}
        };
      }
      """;
  }

  private static (ITypeSymbol core, bool nullable) Unwrap(ITypeSymbol t) =>
    t is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } n
      ? (n.TypeArguments[0], true)
      : (t, t.NullableAnnotation == NullableAnnotation.Annotated);

  private static string BindExpr(IPropertySymbol p)
  {
    var (core, nullable) = Unwrap(p.Type);
    if (core.TypeKind != TypeKind.Enum) return $"e.{p.Name}";
    return nullable ? $"e.{p.Name} is null ? null : (int?)e.{p.Name}" : $"(int)e.{p.Name}";
  }

  private static string ReadExpr(IPropertySymbol p, int i)
  {
    var (core, nullable) = Unwrap(p.Type);
    var expr = core.TypeKind == TypeKind.Enum
      ? $"({core.ToDisplayString()})r.GetInt32({i})"
      : core.SpecialType switch
      {
        SpecialType.System_Int32 => $"r.GetInt32({i})",
        SpecialType.System_Int64 => $"r.GetInt64({i})",
        SpecialType.System_Boolean => $"r.GetBoolean({i})",
        SpecialType.System_String => $"r.GetString({i})",
        SpecialType.System_Double => $"r.GetDouble({i})",
        SpecialType.System_Decimal => $"r.GetDecimal({i})",
        SpecialType.System_DateTime => $"r.GetDateTime({i})",
        _ => throw new NotSupportedException(core.ToDisplayString()) // report a diagnostic instead
      };
    // return nullable ? $"r.IsDBNull({i}) ? null : {expr}" : expr;
    return nullable || core.IsReferenceType
        ? $"r.IsDBNull({i}) ? null : {expr}"
        : expr;
  }

  private static bool IsMapped(IPropertySymbol p)
  {
    if (p.DeclaredAccessibility != Accessibility.Public || p.IsStatic || p.IsIndexer)
      return false;

    // Read() uses an object initializer, so the setter must be public (or init)
    if (p.SetMethod is not { DeclaredAccessibility: Accessibility.Public })
      return false;

    var (core, _) = Unwrap(p.Type);

    if (core.TypeKind == TypeKind.Enum)
      return true;

    return core.SpecialType is
      SpecialType.System_Boolean or
      SpecialType.System_String or
      SpecialType.System_Int32 or
      SpecialType.System_Int64 or
      SpecialType.System_Double or
      SpecialType.System_Decimal or
      SpecialType.System_DateTime;
  }

}
