# Changelog

All notable changes to `Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema` are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.0-preview.1.0.0] - 2026-12-18

### Added

- `AddPureQLParameters`, an extension method of `OpenApiOptions` that adds everything the parameter schemas need in one call.

### Changed

- **Breaking:** `PureQLParametersDocumentTransformer` and `PureQLParametersSchemaTransformer` are no longer public, because one does not work without the other. Replace `options.AddSchemaTransformer<PureQLParametersSchemaTransformer>()` and `options.AddDocumentTransformer<PureQLParametersDocumentTransformer>()` with `options.AddPureQLParameters()`.

### Fixed

- An application's own type named `IParameterType`, `IParameter` or `IListParameter` keeps the schema ASP.NET Core generates for it. Previously, any component with one of these names was replaced with the PureQL schema. If a document has both a PureQL type and your own type with the same name, ASP.NET Core still writes one component for both; see "Types with the same names" in the README.

## [0.1.0-preview.0.3.0] - 2026-11-11

### Added

- .NET 11 support: the package now targets net10.0 and net11.0.

## [0.1.0-preview.0.2.0] - 2026-11-01

### Added

- `PureQLParametersSchemaTransformer`: an `IOpenApiSchemaTransformer` that makes the items of a collection and the values of a dictionary of `IParameterType`, `IParameter` or `IListParameter` reference their components. With the serialization converters registered, ASP.NET Core wrote `IParameter[]` as `{"type":"array"}` and `IReadOnlyDictionary<string, IParameter>` as `{"type":"object"}`, without the reference, and a document whose parameters were only such values had no `IParameter` component for `PureQLParametersDocumentTransformer` to replace. Register it next to the document transformer.

## [0.1.0-preview.0.1.0] - 2026-11-01

### Added

- `PureQLParametersDocumentTransformer`: an `IOpenApiDocumentTransformer` that replaces the schemas ASP.NET Core generates for `IParameterType`, `IParameter` and `IListParameter` with schemas matching their JSON, as written by `Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.Serialization`: `{"name","nullable"}` with the 16 PureQL type names as an `enum`, `{"type","value"}` and `{"type","value","items"}`, with descriptions and examples. AOT-compatible.

[Unreleased]: https://github.com/kudima03/Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema/compare/0.1.0-preview.1.0.0...HEAD
[0.1.0-preview.1.0.0]: https://github.com/kudima03/Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema/compare/0.1.0-preview.0.3.0...0.1.0-preview.1.0.0
[0.1.0-preview.0.3.0]: https://github.com/kudima03/Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema/compare/0.1.0-preview.0.2.0...0.1.0-preview.0.3.0
[0.1.0-preview.0.2.0]: https://github.com/kudima03/Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema/compare/0.1.0-preview.0.1.0...0.1.0-preview.0.2.0
[0.1.0-preview.0.1.0]: https://github.com/kudima03/Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.OpenAPI.Schema/releases/tag/0.1.0-preview.0.1.0
