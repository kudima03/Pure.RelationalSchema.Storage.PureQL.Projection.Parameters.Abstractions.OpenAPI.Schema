namespace Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema.Tests.Domain;

/// <summary>A request body that holds only the application's own types.</summary>
public sealed record Command(
    IParameter Parameter,
    IParameterType Type,
    IListParameter List
);
