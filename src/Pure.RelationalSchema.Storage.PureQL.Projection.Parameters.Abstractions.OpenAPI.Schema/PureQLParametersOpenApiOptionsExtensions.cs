using Microsoft.AspNetCore.OpenApi;

namespace Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema;

/// <summary>
/// Adds the schemas of the query parameter abstractions of
/// <c>Pure.RelationalSchema.Storage.PureQL.Projection</c> to the OpenAPI documents of an
/// application.
/// </summary>
public static class PureQLParametersOpenApiOptionsExtensions
{
    /// <summary>
    /// Replaces the component schemas ASP.NET Core generates for <c>IParameterType</c>,
    /// <c>IParameter</c> and <c>IListParameter</c> with schemas matching their JSON as
    /// written by
    /// <c>Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.Serialization</c>,
    /// and makes the items of a collection and the values of a dictionary of them
    /// reference those components.
    /// </summary>
    /// <remarks>
    /// Only the components of those types are replaced: the application's own types with
    /// the same short names keep their schemas.
    /// </remarks>
    /// <param name="options">The options of the OpenAPI document.</param>
    /// <returns>The same options, for further configuration.</returns>
    public static OpenApiOptions AddPureQLParameters(this OpenApiOptions options)
    {
        return options
            .AddSchemaTransformer(new PureQLParametersSchemaTransformer())
            .AddDocumentTransformer(new PureQLParametersDocumentTransformer());
    }
}
