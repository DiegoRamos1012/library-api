using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Library.Api.Common.Utils;

public sealed class OptionalSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        var optionalType = context.Type;
        if (!optionalType.IsGenericType ||
            optionalType.GetGenericTypeDefinition() != typeof(Optional<>))
        {
            return;
        }

        if (schema is not OpenApiSchema mutableSchema)
            return;

        var valueType = optionalType.GetGenericArguments()[0];
        var valueSchema = context.SchemaGenerator.GenerateSchema(valueType, context.SchemaRepository);

        mutableSchema.Type = null;
        mutableSchema.Items = null;
        mutableSchema.Properties = null;
        mutableSchema.Required = null;
        mutableSchema.AllOf = null;
        mutableSchema.OneOf = null;
        mutableSchema.Enum = null;
        mutableSchema.AdditionalProperties = null;
        mutableSchema.AnyOf =
        [
            valueSchema,
            new OpenApiSchema { Type = JsonSchemaType.Null }
        ];
    }
}



