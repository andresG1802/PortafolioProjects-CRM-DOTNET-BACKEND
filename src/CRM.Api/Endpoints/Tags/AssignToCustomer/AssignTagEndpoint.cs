using CRM.Api.Requests.Tags;
using CRM.Api.Services.Tags;
using FastEndpoints;

namespace CRM.Api.Endpoints.Tags.AssignToCustomer;

public class AssignTagEndpoint(TagService tagService) : Endpoint<AssignTagRequest>
{
    public override void Configure()
    {
        Post("/customers/{customerId}/tags/{tagId}");
    }

    public override async Task HandleAsync(AssignTagRequest req, CancellationToken ct)
    {
        var result = await tagService.AssignToCustomerAsync(req.CustomerId, req.TagId, ct);

        switch (result)
        {
            case TagAssignResult.CustomerNotFound:
            case TagAssignResult.TagNotFound:
                await Send.NotFoundAsync(ct);
                return;
            case TagAssignResult.AlreadyAssigned:
                AddError(r => r.TagId, "This tag is already assigned to the customer.");
                ThrowIfAnyErrors();
                return;
            default:
                await Send.NoContentAsync(ct);
                return;
        }
    }
}
