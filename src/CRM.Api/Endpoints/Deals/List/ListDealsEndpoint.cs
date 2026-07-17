using CRM.Api.Common;
using CRM.Api.Requests.Deals;
using CRM.Api.Responses.Deals;
using CRM.Api.Services.Deals;
using FastEndpoints;

namespace CRM.Api.Endpoints.Deals.List;

public class ListDealsEndpoint(DealService dealService) : Endpoint<ListDealsRequest, PagedResponse<DealResponse>>
{
    public override void Configure()
    {
        Get("/deals");
    }

    public override async Task HandleAsync(ListDealsRequest req, CancellationToken ct)
    {
        var response = await dealService.ListAsync(req, ct);
        await Send.OkAsync(response, ct);
    }
}
