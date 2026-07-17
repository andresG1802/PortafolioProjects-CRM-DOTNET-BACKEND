using CRM.Api.Requests.Tags;
using CRM.Api.Responses.Tags;
using CRM.Api.Services.Tags;
using FastEndpoints;

namespace CRM.Api.Endpoints.Tags.ListByCustomer;

public class ListCustomerTagsEndpoint(TagService tagService) : Endpoint<ListCustomerTagsRequest, IReadOnlyList<TagResponse>>
{
    public override void Configure()
    {
        Get("/customers/{customerId}/tags");
    }

    public override async Task HandleAsync(ListCustomerTagsRequest req, CancellationToken ct)
    {
        var response = await tagService.ListByCustomerAsync(req.CustomerId, ct);
        await Send.OkAsync(response, ct);
    }
}
