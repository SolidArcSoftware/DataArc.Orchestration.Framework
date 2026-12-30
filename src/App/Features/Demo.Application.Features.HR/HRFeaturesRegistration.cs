using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Domain.HR.Policies;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Services;

namespace Demo.Application.Features.HR
{
    public static class HRFeaturesRegistration
    {
        public static IServiceCollection AddHRFeatures(this IServiceCollection services)
        {
            // HR Policies
            services.AddScoped<IEmployeeOnboardingPolicy, OnboardEmployeePolicy>();
            // HR features / services
            services.TryAddScoped<IEmployeeOnboardingService, EmployeeOnboardingService>();

            return services;
        }
    }
}