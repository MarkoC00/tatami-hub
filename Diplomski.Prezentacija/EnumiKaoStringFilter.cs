using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Nodes;

namespace Diplomski.Prezentacija
{
    public class EnumiKaoStringFilter : ISchemaFilter
    {
        public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
        {
            if (!context.Type.IsEnum) return;
            if (schema is not OpenApiSchema concreteSchema) return;

            concreteSchema.Type = JsonSchemaType.String;
            concreteSchema.Format = null;
            concreteSchema.Enum = Enum.GetNames(context.Type)
                .Select(n => (JsonNode)JsonValue.Create(n)!)
                .ToList();
        }
    }
}
