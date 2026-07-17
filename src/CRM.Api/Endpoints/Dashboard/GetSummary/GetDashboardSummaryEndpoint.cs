using CRM.Api.Responses.Dashboard;
using CRM.Api.Services.Dashboard;
using FastEndpoints;

namespace CRM.Api.Endpoints.Dashboard.GetSummary;

public class GetDashboardSummaryEndpoint(DashboardService dashboardService) : EndpointWithoutRequest<DashboardResponse>
{
    public override void Configure()
    {
        Get("/dashboard/summary");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var response = await dashboardService.GetSummaryAsync(ct);
        await Send.OkAsync(response, ct);
    }
}
