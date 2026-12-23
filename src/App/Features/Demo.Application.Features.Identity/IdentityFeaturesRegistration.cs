using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Policies;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Services;
using Demo.Application.Features.Identity.UseCases.UserImports.Services;

namespace Demo.Application.Features.Identity
{
    public static class IdentityFeaturesRegistration
    {
        public static IServiceCollection AddIdentityFeatures(this IServiceCollection services) {
            // Employee Onboarding Use Case Features
            services.TryAddScoped<IEmployeeOnboardingPolicy, EmployeeOnboardingPolicy>();
            services.TryAddScoped<IEmployeeOnboardingService, EmployeeOnboardingService>();

            // User Imports Use Case Features
            services.TryAddScoped<IUserImportsService, UserImportsService>();

            // Use Cases ...

            return services;
        }
    }
}