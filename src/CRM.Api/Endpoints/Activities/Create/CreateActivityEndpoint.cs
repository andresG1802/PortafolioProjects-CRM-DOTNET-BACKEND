using CRM.Api.Endpoints.Activities.GetById;
using CRM.Api.Requests.Activities;
using CRM.Api.Responses.Activities;
using CRM.Api.Services.Activities;
using FastEndpoints;

namespace CRM.Api.Endpoints.Activities.Create;

public class CreateActivityEndpoint(ActivityService activityService) : Endpoint<CreateActivityRequest, ActivityResponse>
{
    public override void Configure()
    {
        Post("/activities");
    }

    public override async Task HandleAsync(CreateActivityRequest req, CancellationToken ct)
    {
        var response = await activityService.CreateAsync(req, ct);
        await Send.CreatedAtAsync<GetActivityEndpoint>(new { id = response.Id }, response, cancellation: ct);
    }
}
