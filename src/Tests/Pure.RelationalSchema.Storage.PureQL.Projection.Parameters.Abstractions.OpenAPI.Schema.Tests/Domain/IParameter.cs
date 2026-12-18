namespace Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema.Tests.Domain;

/// <summary>An application's own type with the short name of a PureQL type.</summary>
public interface IParameter
{
    public string Param { get; }

    public int Position { get; }
}
