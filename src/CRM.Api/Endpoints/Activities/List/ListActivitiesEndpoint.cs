using CRM.Api.Common;
using CRM.Api.Requests.Activities;
using CRM.Api.Responses.Activities;
using CRM.Api.Services.Activities;
using FastEndpoints;

namespace CRM.Api.Endpoints.Activities.List;

public class ListActivitiesEndpoint(ActivityService activityService) : Endpoint<ListActivitiesRequest, PagedResponse<ActivityResponse>>
{
    public override void Configure()
    {
        Get("/activities");
    }

    public override async Task HandleAsync(ListActivitiesRequest req, CancellationToken ct)
    {
        var response = await activityService.ListAsync(req, ct);
        await Send.OkAsync(response, ct);
    }
}
