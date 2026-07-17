using CRM.Api.Requests.Activities;
using CRM.Api.Services.Activities;
using FastEndpoints;

namespace CRM.Api.Endpoints.Activities.Delete;

public class DeleteActivityEndpoint(ActivityService activityService) : Endpoint<DeleteActivityRequest>
{
    public override void Configure()
    {
        Delete("/activities/{id}");
    }

    public override async Task HandleAsync(DeleteActivityRequest req, CancellationToken ct)
    {
        var deleted = await activityService.DeleteAsync(req.Id, ct);
        if (!deleted)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
