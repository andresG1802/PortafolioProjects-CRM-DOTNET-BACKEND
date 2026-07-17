using CRM.Api.Requests.Deals;
using CRM.Api.Responses.Deals;
using CRM.Api.Services.Deals;
using FastEndpoints;

namespace CRM.Api.Endpoints.Deals.Update;

public class UpdateDealEndpoint(DealService dealService) : Endpoint<UpdateDealRequest, DealResponse>
{
    public override void Configure()
    {
        Put("/deals/{id}");
    }

    public override async Task HandleAsync(UpdateDealRequest req, CancellationToken ct)
    {
        var response = await dealService.UpdateAsync(req, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
