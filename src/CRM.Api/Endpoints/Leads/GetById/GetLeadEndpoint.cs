using CRM.Api.Requests.Leads;
using CRM.Api.Responses.Leads;
using CRM.Api.Services.Leads;
using FastEndpoints;

namespace CRM.Api.Endpoints.Leads.GetById;

public class GetLeadEndpoint(LeadService leadService) : Endpoint<GetLeadRequest, LeadResponse>
{
    public override void Configure()
    {
        Get("/leads/{id}");
    }

    public override async Task HandleAsync(GetLeadRequest req, CancellationToken ct)
    {
        var response = await leadService.GetByIdAsync(req.Id, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
