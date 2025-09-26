using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace AcademicRegistry.Api.Swagger;

/// <summary>
/// Agrega respuestas de error comunes (400,404,409,500) a cada operación.
/// </summary>
public class CommonErrorResponsesOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Responses.TryAdd("400", Create("Bad Request - Validación"));
        operation.Responses.TryAdd("404", Create("No encontrado"));
        operation.Responses.TryAdd("409", Create("Conflicto - Regla de negocio"));
        operation.Responses.TryAdd("500", Create("Error interno"));
    }

    private static OpenApiResponse Create(string desc) => new() { Description = desc };
}
