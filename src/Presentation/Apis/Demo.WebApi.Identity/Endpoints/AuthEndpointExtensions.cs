using Microsoft.AspNetCore.Mvc;

using Demo.Application.Features.Identity.UserImports.Services;
using Demo.Application.Features.Identity.UserResolution.Dtos;
using Demo.Application.Features.Identity.UserResolution.Services;

namespace Demo.WebApi.Identity.Endpoints
{
    public static class AuthEndpointExtensions
    {
        public static IEndpointRouteBuilder MapAuthEndpoints(
            this IEndpointRouteBuilder endpoints)
        {
            //endpoints.MapPost(
            //    "/api/auth/UserResolution/Receive",
            //    async (IUserResolutionService userResolutionService, CancellationToken cancellationToken) =>
            //    {
            //        var response = await userResolutionService
            //            .ResolveUserAsync(cancellationToken);

            //        return response is null
            //            ? Results.NoContent()
            //            : Results.Ok(response);
            //    })
            //    .WithName("ReceiveUserResolution")
            //    .WithTags("Auth");

            endpoints.MapPost(
                "/api/auth/imports",
                async (IUserImportsService userImportsService) =>
                {
                    var response = await userImportsService.ImportUserData();

                    return Results.Ok(response);
                })
                .WithName("ImportUserData")
                .WithTags("Auth");

            return endpoints;
        }
    }
}   