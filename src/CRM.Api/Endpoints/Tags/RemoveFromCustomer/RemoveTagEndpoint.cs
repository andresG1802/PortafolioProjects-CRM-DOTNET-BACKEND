using CRM.Api.Requests.Tags;
using CRM.Api.Services.Tags;
using FastEndpoints;

namespace CRM.Api.Endpoints.Tags.RemoveFromCustomer;

public class RemoveTagEndpoint(TagService tagService) : Endpoint<RemoveTagRequest>
{
    public override void Configure()
    {
        Delete("/customers/{customerId}/tags/{tagId}");
    }

    public override async Task HandleAsync(RemoveTagRequest req, CancellationToken ct)
    {
        var removed = await tagService.RemoveFromCustomerAsync(req.CustomerId, req.TagId, ct);
        if (!removed)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
