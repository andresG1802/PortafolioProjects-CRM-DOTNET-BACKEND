using CRM.Api.Requests.Activities;
using CRM.Api.Responses.Activities;
using CRM.Api.Services.Activities;
using FastEndpoints;

namespace CRM.Api.Endpoints.Activities.GetById;

public class GetActivityEndpoint(ActivityService activityService) : Endpoint<GetActivityRequest, ActivityResponse>
{
    public override void Configure()
    {
        Get("/activities/{id}");
    }

    public override async Task HandleAsync(GetActivityRequest req, CancellationToken ct)
    {
        var response = await activityService.GetByIdAsync(req.Id, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
