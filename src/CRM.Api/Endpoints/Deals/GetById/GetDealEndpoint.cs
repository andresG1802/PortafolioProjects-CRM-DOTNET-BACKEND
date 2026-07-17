using CRM.Api.Requests.Deals;
using CRM.Api.Responses.Deals;
using CRM.Api.Services.Deals;
using FastEndpoints;

namespace CRM.Api.Endpoints.Deals.GetById;

public class GetDealEndpoint(DealService dealService) : Endpoint<GetDealRequest, DealResponse>
{
    public override void Configure()
    {
        Get("/deals/{id}");
    }

    public override async Task HandleAsync(GetDealRequest req, CancellationToken ct)
    {
        var response = await dealService.GetByIdAsync(req.Id, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
