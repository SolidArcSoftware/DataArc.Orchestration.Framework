using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Dtos;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Services;
using Microsoft.AspNetCore.Mvc;

namespace Demo.WebApi.HR.Endpoints
{
    public static class HREndpointExtensions
    {
        public static IEndpointRouteBuilder MapHREndpoints(
            this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost(
                "/api/hr/onboarding",
                async (
                    [FromServices] IEmployeeOnboardingService employeeOnboardingService,
                    [FromBody] EmployeeOnboardingRequestDto onboardEmployeeRequest) =>
                {
                    var response =
                        await employeeOnboardingService.OnboardEmployeeAsync(
                            onboardEmployeeRequest);

                    if (!string.IsNullOrWhiteSpace(response.FailureReason))
                    {
                        return Results.Problem(
                            detail: response.FailureReason,
                            statusCode: StatusCodes.Status422UnprocessableEntity);
                    }

                    return Results.Ok(response);
                })
                .WithName("OnboardEmployee")
                .WithTags("HR");

            return endpoints;
        }
    }
}