using PureQLParameter = Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.Parameter.IParameter;

namespace Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema.Tests.Domain;

/// <summary>
/// A request body that holds a PureQL parameter, then the application's own type with the
/// same short name.
/// </summary>
public sealed record ParameterFirstCommand(PureQLParameter Bound, IParameter Own);
