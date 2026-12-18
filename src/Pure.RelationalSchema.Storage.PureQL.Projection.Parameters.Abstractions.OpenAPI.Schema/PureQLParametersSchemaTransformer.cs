using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema;

/// <summary>
/// Marks the schemas of <c>IParameterType</c>, <c>IParameter</c> and
/// <c>IListParameter</c>, so that <see cref="PureQLParametersDocumentTransformer"/>
/// replaces only their components and not those of other types with the same short names.
/// Also restores the schema of the items of a collection and of the values of a
/// dictionary of those types, so that they reference the components.
/// </summary>
/// <remarks>
/// With the converters of
/// <c>Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.Serialization</c>
/// registered, ASP.NET Core still references the component of a parameter it meets as a
/// property, a body or a response, but writes a collection of them as
/// <c>{"type":"array"}</c> and a dictionary of them as <c>{"type":"object"}</c>, without
/// the reference. This transformer sets <c>items</c> or <c>additionalProperties</c> to
/// the schema ASP.NET Core generates for the element type, which it then turns into a
/// reference to that type's component. Other schemas are left as they are. The types are
/// matched by their full names, so the package does not reference the abstractions. The
/// mark is kept in the schema's <c>Metadata</c>, which is not written to the document.
/// </remarks>
internal sealed class PureQLParametersSchemaTransformer : IOpenApiSchemaTransformer
{
    /// <summary>
    /// The <c>Metadata</c> key that marks the schema of a parameter abstraction.
    /// </summary>
    internal const string Mark = "x-pureql-parameter";

    private const string AbstractionsNamespace =
        "Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions";

    private static readonly HashSet<string> ParameterTypes =
    [
        $"{AbstractionsNamespace}.ParameterType.IParameterType",
        $"{AbstractionsNamespace}.Parameter.IParameter",
        $"{AbstractionsNamespace}.ListParameter.IListParameter",
    ];

    /// <summary>
    /// Marks the schema of a parameter abstraction. Sets <c>items</c> of a collection, or
    /// <c>additionalProperties</c> of a dictionary, whose element type is one of the
    /// parameter abstractions to the schema of that type, which ASP.NET Core writes as a
    /// reference to its component.
    /// </summary>
    /// <param name="schema">The schema to transform.</param>
    /// <param name="context">The transformer context: the schema's type, and the
    /// schemas of other types.</param>
    /// <param name="cancellationToken">Cancels generating the element type's schema.
    /// </param>
    /// <returns>A task that completes when the schema is transformed.</returns>
    public async Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken
    )
    {
        JsonTypeInfo type = context.JsonTypeInfo;

        if (IsParameterType(type.Type))
        {
            schema.Metadata ??= new Dictionary<string, object>();
            schema.Metadata[Mark] = true;
        }

        if (type.ElementType is not { } elementType || !IsParameterType(elementType))
        {
            return;
        }

        OpenApiSchema element = await context.GetOrCreateSchemaAsync(
            elementType,
            cancellationToken: cancellationToken
        );

        if (type.Kind == JsonTypeInfoKind.Dictionary)
        {
            schema.AdditionalProperties = element;
        }
        else
        {
            schema.Items = element;
        }
    }

    private static bool IsParameterType(Type type)
    {
        return type.FullName is { } name && ParameterTypes.Contains(name);
    }
}
