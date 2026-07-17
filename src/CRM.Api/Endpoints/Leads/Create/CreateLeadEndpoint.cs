using CRM.Api.Endpoints.Leads.GetById;
using CRM.Api.Requests.Leads;
using CRM.Api.Responses.Leads;
using CRM.Api.Services.Leads;
using FastEndpoints;

namespace CRM.Api.Endpoints.Leads.Create;

public class CreateLeadEndpoint(LeadService leadService) : Endpoint<CreateLeadRequest, LeadResponse>
{
    public override void Configure()
    {
        Post("/leads");
    }

    public override async Task HandleAsync(CreateLeadRequest req, CancellationToken ct)
    {
        var response = await leadService.CreateAsync(req, ct);
        await Send.CreatedAtAsync<GetLeadEndpoint>(new { id = response.Id }, response, cancellation: ct);
    }
}
