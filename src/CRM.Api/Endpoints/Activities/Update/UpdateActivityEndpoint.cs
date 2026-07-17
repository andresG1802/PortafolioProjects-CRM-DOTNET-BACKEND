using CRM.Api.Requests.Activities;
using CRM.Api.Responses.Activities;
using CRM.Api.Services.Activities;
using FastEndpoints;

namespace CRM.Api.Endpoints.Activities.Update;

public class UpdateActivityEndpoint(ActivityService activityService) : Endpoint<UpdateActivityRequest, ActivityResponse>
{
    public override void Configure()
    {
        Put("/activities/{id}");
    }

    public override async Task HandleAsync(UpdateActivityRequest req, CancellationToken ct)
    {
        var response = await activityService.UpdateAsync(req, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
