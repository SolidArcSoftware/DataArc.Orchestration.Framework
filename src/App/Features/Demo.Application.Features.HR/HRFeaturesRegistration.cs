using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Services;
using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies;

namespace Demo.Application.Features.HR
{
    public static class HRFeaturesRegistration
    {
        public static IServiceCollection AddHRFeatures(this IServiceCollection services) {
            
            // HR Employee Onboarding Use Case(s)
            services.TryAddScoped<IEmployeeOnboardingPolicy, EmployeeOnboardingPolicy>();
            services.TryAddScoped<IEmployeeOnboardingService, EmployeeOnboardingService>();

            // HR ... Next Use Case
            return services;
        }
    }
}