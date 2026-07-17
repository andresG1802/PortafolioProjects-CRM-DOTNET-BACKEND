using CRM.Api.Endpoints.Deals.GetById;
using CRM.Api.Requests.Deals;
using CRM.Api.Responses.Deals;
using CRM.Api.Services.Deals;
using FastEndpoints;

namespace CRM.Api.Endpoints.Deals.Create;

public class CreateDealEndpoint(DealService dealService) : Endpoint<CreateDealRequest, DealResponse>
{
    public override void Configure()
    {
        Post("/deals");
    }

    public override async Task HandleAsync(CreateDealRequest req, CancellationToken ct)
    {
        var response = await dealService.CreateAsync(req, ct);
        if (response is null)
        {
            AddError(r => r.CustomerId, "Customer not found.");
            ThrowIfAnyErrors();
        }

        await Send.CreatedAtAsync<GetDealEndpoint>(new { id = response!.Id }, response, cancellation: ct);
    }
}
