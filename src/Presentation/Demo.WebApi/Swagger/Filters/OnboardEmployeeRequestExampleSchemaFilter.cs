using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Dtos;

using Swashbuckle.AspNetCore.SwaggerGen;

namespace Demo.WebApi.Swagger
{
    public sealed class OnboardEmployeeRequestExampleSchemaFilter : ISchemaFilter
    {
        public void Apply(
            OpenApiSchema schema,
            SchemaFilterContext context)
        {
            if (context.Type != typeof(OnboardEmployeeRequestDto))
                return;

            schema.Example = new OpenApiObject
            {
                ["userName"] =
                    new OpenApiString("employee1@solidarcsoftware.com"),

                ["annualSalary"] =
                    new OpenApiDouble(85000),

                ["currencyCode"] =
                    new OpenApiString("USD"),

                ["reason"] =
                    new OpenApiString("Demo employee onboarding")
            };
        }
    }
}