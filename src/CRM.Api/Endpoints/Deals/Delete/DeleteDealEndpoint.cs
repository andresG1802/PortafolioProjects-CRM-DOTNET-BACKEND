using CRM.Api.Requests.Deals;
using CRM.Api.Services.Deals;
using FastEndpoints;

namespace CRM.Api.Endpoints.Deals.Delete;

public class DeleteDealEndpoint(DealService dealService) : Endpoint<DeleteDealRequest>
{
    public override void Configure()
    {
        Delete("/deals/{id}");
    }

    public override async Task HandleAsync(DeleteDealRequest req, CancellationToken ct)
    {
        var deleted = await dealService.DeleteAsync(req.Id, ct);
        if (!deleted)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
