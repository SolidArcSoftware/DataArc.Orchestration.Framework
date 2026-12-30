using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Services;
using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies;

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