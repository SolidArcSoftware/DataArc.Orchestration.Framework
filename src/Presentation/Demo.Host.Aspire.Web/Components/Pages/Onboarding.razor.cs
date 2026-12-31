using System.Diagnostics;
using System.Text.Json;

using Microsoft.AspNetCore.Components;

namespace Demo.Host.Aspire.Web.Components.Pages;

public partial class Onboarding
{
    [Inject]
    public IHttpClientFactory HttpClientFactory { get; set; } = null!;

    protected string UserName { get; set; } =
        "employee1@solidarcsoftware.com";

    protected decimal AnnualSalary { get; set; } = 85_000;

    protected string CurrencyCode { get; set; } = "USD";

    protected string Reason { get; set; } =
        "Demo employee onboarding";

    protected bool IsOnboarding { get; set; }

    protected string? SuccessMessage { get; set; }

    protected string? ErrorMessage { get; set; }

    protected async Task OnboardEmployeeAsync()
    {
        IsOnboarding = true;
        SuccessMessage = null;
        ErrorMessage = null;

        var stopwatch = Stopwatch.StartNew();

        try
        {
            var client =
                HttpClientFactory.CreateClient("DataArcApi");

            var request = new OnboardEmployeeRequest
            {
                UserName = UserName,
                AnnualSalary = AnnualSalary,
                CurrencyCode = CurrencyCode,
                Reason = Reason
            };

            using var response = await client.PostAsJsonAsync(
                "/api/hr/onboarding",
                request);

            stopwatch.Stop();

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = await GetFailureMessageAsync(
                    response,
                    stopwatch.ElapsedMilliseconds);

                return;
            }

            var result =
                await response.Content
                    .ReadFromJsonAsync<OnboardEmployeeResponse>();

            if (result == null)
            {
                ErrorMessage =
                    "User onboarding completed but no response was returned.";

                return;
            }

            SuccessMessage =
                $"Identity user {UserName} was successfully onboarded in " +
                $"{stopwatch.ElapsedMilliseconds:N0} milliseconds. " +
                $"Created records: " +
                $"HR Employee {result.EmployeeId:N0}, " +
                $"HR Department Assignment {result.EmployeeDepartmentId:N0}, " +
                $"Finance Payroll Record {result.PayrollRecordId:N0}, " +
                $"IT Access Request {result.AccessRequestId:N0}, " +
                $"and Operations Onboarding Task {result.OnboardingTaskId:N0}.";
        }
        catch (Exception exception)
        {
            stopwatch.Stop();

            ErrorMessage =
                $"User onboarding failed after " +
                $"{stopwatch.ElapsedMilliseconds:N0} milliseconds. " +
                $"{exception.Message}";
        }
        finally
        {
            IsOnboarding = false;
        }
    }

    private static async Task<string> GetFailureMessageAsync(
        HttpResponseMessage response,
        long elapsedMilliseconds)
    {
        var content =
            await response.Content.ReadAsStringAsync();

        if (!string.IsNullOrWhiteSpace(content))
        {
            try
            {
                using var document =
                    JsonDocument.Parse(content);

                if (document.RootElement.TryGetProperty(
                        "detail",
                        out var detailElement))
                {
                    var detail =
                        detailElement.GetString();

                    if (!string.IsNullOrWhiteSpace(detail))
                    {
                        return
                            $"Employee onboarding was rejected after " +
                            $"{elapsedMilliseconds:N0} milliseconds. " +
                            $"{detail}";
                    }
                }
            }
            catch (JsonException)
            {
                // Fall through to the generic response below.
            }
        }

        return
            $"Employee onboarding failed after " +
            $"{elapsedMilliseconds:N0} milliseconds.";
    }

    private sealed class OnboardEmployeeRequest
    {
        public string UserName { get; set; } = string.Empty;

        public decimal AnnualSalary { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;
    }

    public sealed class OnboardEmployeeResponse
    {
        public int EmployeeId { get; set; }
        public int EmployeeDepartmentId { get; set; }
        public int PayrollRecordId { get; set; }
        public int AccessRequestId { get; set; }
        public int OnboardingTaskId { get; set; }
    }
}