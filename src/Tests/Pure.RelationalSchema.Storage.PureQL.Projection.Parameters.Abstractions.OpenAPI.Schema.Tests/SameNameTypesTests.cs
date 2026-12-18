using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema.Tests.Domain;

namespace Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema.Tests;

/// <summary>
/// An application's own types with the short names of the PureQL types, alone in a
/// document and together with the PureQL types. ASP.NET Core names a component after the
/// short name and keeps one component per name: that of the type it meets first.
/// </summary>
public sealed record SameNameTypesTests
{
    private static async Task<JsonNode> Generated(Delegate handler)
    {
        return Schemas(
            await new ConvertedOpenApiApplication(handler, _ => { }).DocumentAsync()
        );
    }

    private static async Task<JsonNode> Transformed(Delegate handler)
    {
        return Schemas(await new ConvertedOpenApiApplication(handler).DocumentAsync());
    }

    private static async Task<JsonNode> ExpectedParameter()
    {
        return JsonNode.Parse(await File.ReadAllTextAsync("Expected/Components.json"))![
            "IParameter"
        ]!;
    }

    private static JsonNode Schemas(JsonObject document)
    {
        return document["components"]!["schemas"]!;
    }

    private static string Reference(JsonNode schemas, string component, string property)
    {
        return schemas[component]!["properties"]![property]!["$ref"]!.GetValue<string>();
    }

    [Fact]
    public async Task OwnTypesAreLeftAsTheyAre()
    {
        Delegate handler = ([FromBody] Command command) => Results.Ok();

        JsonNode schemas = await Transformed(handler);

        Assert.True(
            JsonNode.DeepEquals(await Generated(handler), schemas),
            schemas.ToString()
        );
    }

    [Fact]
    public async Task ParameterMetFirstTakesTheSharedComponent()
    {
        JsonNode schemas = await Transformed(
            ([FromBody] ParameterFirstCommand command) => Results.Ok()
        );

        Assert.True(
            JsonNode.DeepEquals(await ExpectedParameter(), schemas["IParameter"])
        );
        Assert.Equal(
            "#/components/schemas/IParameter",
            Reference(schemas, "ParameterFirstCommand", "bound")
        );
        Assert.Equal(
            "#/components/schemas/IParameter",
            Reference(schemas, "ParameterFirstCommand", "own")
        );
    }

    [Fact]
    public async Task OwnTypeMetFirstKeepsTheSharedComponent()
    {
        Delegate handler = ([FromBody] OwnFirstCommand command) => Results.Ok();

        JsonNode schemas = await Transformed(handler);

        Assert.NotNull(schemas["IParameter"]!["properties"]!["position"]);
        Assert.True(
            JsonNode.DeepEquals(await Generated(handler), schemas),
            schemas.ToString()
        );
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task OwnTypeWithItsOwnReferenceIdHasItsOwnComponent(bool parameterFirst)
    {
        JsonNode schemas = Schemas(
            await new ConvertedOpenApiApplication(
                parameterFirst
                    ? ([FromBody] ParameterFirstCommand command) => Results.Ok()
                    : ([FromBody] OwnFirstCommand command) => Results.Ok(),
                options =>
                {
                    _ = options.AddPureQLParameters();
                    options.CreateSchemaReferenceId = type =>
                        type.Type == typeof(IParameter)
                            ? "DomainParameter"
                            : OpenApiOptions.CreateDefaultSchemaReferenceId(type);
                }
            ).DocumentAsync()
        );
        string command = parameterFirst ? "ParameterFirstCommand" : "OwnFirstCommand";

        Assert.True(
            JsonNode.DeepEquals(await ExpectedParameter(), schemas["IParameter"])
        );
        Assert.NotNull(schemas["DomainParameter"]!["properties"]!["position"]);
        Assert.Equal(
            "#/components/schemas/IParameter",
            Reference(schemas, command, "bound")
        );
        Assert.Equal(
            "#/components/schemas/DomainParameter",
            Reference(schemas, command, "own")
        );
    }
}
