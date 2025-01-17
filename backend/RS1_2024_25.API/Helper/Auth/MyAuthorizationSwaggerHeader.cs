using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace RS1_2024_25.API.Helper.Auth
{
    public class MyAuthorizationSwaggerHeader : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            
            var hasAuthorize = context.MethodInfo.DeclaringType
                                    .GetCustomAttributes(true)
                                    .OfType<AuthorizeAttribute>()
                                    .Any()
                                || context.MethodInfo
                                    .GetCustomAttributes(true)
                                    .OfType<AuthorizeAttribute>()
                                    .Any();

            
            if (!hasAuthorize)
                return;

            
            if (operation.Parameters == null)
                operation.Parameters = new List<OpenApiParameter>();

            
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "Authorization",
                In = ParameterLocation.Header,
                Description = "Upiši Bearer <JWT_Token>",
                Required = true,// za `[Authorize]` endpoint je obavezno
                Schema = new OpenApiSchema { Type="string"}
            });
        }
    }
}
    

