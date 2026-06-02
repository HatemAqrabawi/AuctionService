using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace AuctionService.API.Swagger;

public class IdempotencyHeaderOperationFilter
    : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        operation.Parameters ??=
            new List<OpenApiParameter>();


        operation.Parameters.Add(
            new OpenApiParameter
            {
                Name = "Idempotency-Key",
                In = ParameterLocation.Header,
                Required = true,
                Description =
                    "Unique request id for replay protection for same request",
                Schema = new OpenApiSchema
                {
                    Type = "string"
                }
            });
    }
}