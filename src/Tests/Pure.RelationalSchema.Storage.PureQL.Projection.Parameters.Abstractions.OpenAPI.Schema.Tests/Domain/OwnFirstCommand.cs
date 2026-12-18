using PureQLParameter = Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.Parameter.IParameter;

namespace Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema.Tests.Domain;

/// <summary>
/// A request body that holds the application's own type, then a PureQL parameter with the
/// same short name.
/// </summary>
public sealed record OwnFirstCommand(IParameter Own, PureQLParameter Bound);
